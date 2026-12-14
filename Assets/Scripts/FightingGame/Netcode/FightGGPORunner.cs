using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityGGPO;
using FightingGame.Simulation;

namespace FightingGame.Netcode
{
    public enum FightSessionMode
    {
        VsCPU = 0,
        Local2P = 1,
        RollbackSyncTest = 2,
        GGPOOnline = 3
    }

    public class FightGGPORunner : MonoBehaviour
    {
        private const float FIXED_STEP = 1f / 60f;
        private const int MAX_FRAME_STEPS_PER_UPDATE = 4;

        private static readonly GGPO.LogDelegate StaticLogDelegate = OnGGPOLog;

        [Header("Match Setup")]
        public FightSessionMode Mode = FightSessionMode.VsCPU;
        public AIDifficulty CpuDifficulty = AIDifficulty.Normal;
        public int P1CharacterId = 0;
        public int P2CharacterId = 2;
        public bool SyncTestUseCpuP2 = true;
        public bool AutoStartOnPlay = false;

        [Header("GGPO Online Settings")]
        public int LocalPlayerIndex = 0; // 0 = P1, 1 = P2
        public ushort LocalPort = 7000;
        public string RemoteIp = "127.0.0.1";
        public ushort RemotePort = 7001;
        public int FrameDelay = 2;
        public int SyncTestRollbackFrames = 4;

        public FightGameState State => _state;
        public string StatusText { get; private set; } = "Select Fighters & Mode";
        public int LastPingMs { get; private set; }
        public int LocalFramesBehind { get; private set; }
        public int RollbackCount { get; private set; }
        public int SyncTestChecksPassed { get; private set; }
        public bool SyncTestDesyncDetected { get; private set; }
        public string PluginVersionText { get; private set; } = "Checking...";
        public bool IsSessionActive => _sessionActive;
        public bool IsPaused { get; set; }

        private FightGameState _state;
        private float _accumulator;
        private bool _sessionActive;
        private int _localPlayerHandle = GGPO.INVALID_HANDLE;
        private int _remotePlayerHandle = GGPO.INVALID_HANDLE;
        private int _framesAhead;
        private float _statsTimer;

        private readonly Queue<SyncSnapshot> _syncHistory = new Queue<SyncSnapshot>();

        private struct SyncSnapshot
        {
            public byte[] StateBytes;
            public long P1Input;
            public long P2Input;
        }

        private void Awake()
        {
            Application.runInBackground = true;
            _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            TryQueryPluginInfo();
        }

        private void Start()
        {
            if (AutoStartOnPlay)
            {
                StartCurrentMode();
            }
        }

        private void TryQueryPluginInfo()
        {
            try
            {
                PluginVersionText = $"UnityGGPO v{GGPO.Version} (build {GGPO.BuildNumber})";
            }
            catch (Exception ex)
            {
                PluginVersionText = $"DLL unavailable: {ex.GetType().Name}";
                Debug.LogWarning($"[FightGGPORunner] Could not query UnityGGPO.dll: {ex.Message}");
            }
        }

        public void PreviewCharacters(int p1CharId, int p2CharId)
        {
            P1CharacterId = Mathf.Clamp(p1CharId, 0, FighterRoster.COUNT - 1);
            P2CharacterId = Mathf.Clamp(p2CharId, 0, FighterRoster.COUNT - 1);
            if (!_sessionActive)
            {
                _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            }
        }

        public void StartCurrentMode()
        {
            switch (Mode)
            {
                case FightSessionMode.VsCPU:
                    StartVsCPU(P1CharacterId, P2CharacterId, CpuDifficulty);
                    break;
                case FightSessionMode.Local2P:
                    StartLocal2P(P1CharacterId, P2CharacterId);
                    break;
                case FightSessionMode.RollbackSyncTest:
                    StartRollbackSyncTest(P1CharacterId, P2CharacterId, SyncTestUseCpuP2);
                    break;
                case FightSessionMode.GGPOOnline:
                    StartGGPOOnline(P1CharacterId, P2CharacterId, LocalPlayerIndex, LocalPort, RemoteIp, RemotePort);
                    break;
            }
        }

        public void StartVsCPU(int p1Char, int p2Char, AIDifficulty difficulty)
        {
            StopSession();
            Mode = FightSessionMode.VsCPU;
            P1CharacterId = Mathf.Clamp(p1Char, 0, FighterRoster.COUNT - 1);
            P2CharacterId = Mathf.Clamp(p2Char, 0, FighterRoster.COUNT - 1);
            CpuDifficulty = difficulty;
            _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            _accumulator = 0f;
            RollbackCount = 0;
            _sessionActive = true;
            StatusText = $"1P vs CPU ({difficulty})";
        }

        public void ApplyStartingSuperBonus(int p1SuperBonus)
        {
            if (p1SuperBonus <= 0) return;
            _state.P1.SuperMeter = Mathf.Clamp(_state.P1.SuperMeter + p1SuperBonus, 0, FightGameState.MAX_SUPER_METER);
        }

        public void StartLocal2P(int p1Char = -1, int p2Char = -1)
        {
            StopSession();
            Mode = FightSessionMode.Local2P;
            if (p1Char >= 0) P1CharacterId = Mathf.Clamp(p1Char, 0, FighterRoster.COUNT - 1);
            if (p2Char >= 0) P2CharacterId = Mathf.Clamp(p2Char, 0, FighterRoster.COUNT - 1);
            _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            _accumulator = 0f;
            RollbackCount = 0;
            _sessionActive = true;
            StatusText = "Local 2P Active (60 FPS Deterministic)";
        }

        public void StartRollbackSyncTest(int p1Char = -1, int p2Char = -1, bool cpuP2 = true)
        {
            StopSession();
            Mode = FightSessionMode.RollbackSyncTest;
            if (p1Char >= 0) P1CharacterId = Mathf.Clamp(p1Char, 0, FighterRoster.COUNT - 1);
            if (p2Char >= 0) P2CharacterId = Mathf.Clamp(p2Char, 0, FighterRoster.COUNT - 1);
            SyncTestUseCpuP2 = cpuP2;
            _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            _accumulator = 0f;
            RollbackCount = 0;
            SyncTestChecksPassed = 0;
            SyncTestDesyncDetected = false;
            _syncHistory.Clear();
            _sessionActive = true;
            StatusText = $"Rollback SyncTest ({SyncTestRollbackFrames}f forced rollback)";
        }

        public bool StartGGPOOnline(int p1Char, int p2Char, int localPlayerIndex, ushort localPort, string remoteIp, ushort remotePort)
        {
            StopSession();
            Mode = FightSessionMode.GGPOOnline;
            P1CharacterId = Mathf.Clamp(p1Char, 0, FighterRoster.COUNT - 1);
            P2CharacterId = Mathf.Clamp(p2Char, 0, FighterRoster.COUNT - 1);
            LocalPlayerIndex = Mathf.Clamp(localPlayerIndex, 0, 1);
            LocalPort = localPort;
            RemoteIp = remoteIp;
            RemotePort = remotePort;
            _state = FightGameState.CreateInitial(P1CharacterId, P2CharacterId);
            _accumulator = 0f;
            RollbackCount = 0;
            _framesAhead = 0;
            LastPingMs = 0;
            LocalFramesBehind = 0;

            try
            {
                GGPO.Session.Init(StaticLogDelegate);
                int result = GGPO.Session.StartSession(
                    OnBeginGame,
                    OnAdvanceFrame,
                    OnLoadGameState,
                    OnLogGameState,
                    OnSaveGameState,
                    OnFreeBuffer,
                    OnEventConnectedToPeer,
                    OnEventSynchronizingWithPeer,
                    OnEventSynchronizedWithPeer,
                    OnEventRunning,
                    OnEventConnectionInterrupted,
                    OnEventConnectionResumed,
                    OnEventDisconnectedFromPeer,
                    OnEventTimesync,
                    "HantamLetup",
                    2,
                    LocalPort);

                if (!GGPO.SUCCEEDED(result))
                {
                    StatusText = $"GGPO StartSession failed: {GGPO.GetErrorCodeMessage(result)}";
                    Debug.LogError($"[FightGGPORunner] {StatusText}");
                    return false;
                }

                GGPO.Session.SetDisconnectTimeout(3000);
                GGPO.Session.SetDisconnectNotifyStart(1000);

                for (int i = 0; i < 2; i++)
                {
                    bool isLocal = i == LocalPlayerIndex;
                    var player = new GGPOPlayer
                    {
                        type = isLocal ? GGPOPlayerType.GGPO_PLAYERTYPE_LOCAL : GGPOPlayerType.GGPO_PLAYERTYPE_REMOTE,
                        player_num = i + 1,
                        ip_address = isLocal ? "127.0.0.1" : RemoteIp,
                        port = isLocal ? LocalPort : RemotePort
                    };

                    int addResult = GGPO.Session.AddPlayer(player, out int handle);
                    if (!GGPO.SUCCEEDED(addResult))
                    {
                        StatusText = $"AddPlayer({i + 1}) failed: {GGPO.GetErrorCodeMessage(addResult)}";
                        Debug.LogError($"[FightGGPORunner] {StatusText}");
                        StopSession();
                        return false;
                    }

                    if (isLocal)
                    {
                        _localPlayerHandle = handle;
                        GGPO.Session.SetFrameDelay(handle, FrameDelay);
                    }
                    else
                    {
                        _remotePlayerHandle = handle;
                    }
                }

                _sessionActive = true;
                StatusText = $"GGPO P{LocalPlayerIndex + 1} :{LocalPort} -> {RemoteIp}:{RemotePort}";
                return true;
            }
            catch (Exception ex)
            {
                StatusText = $"GGPO Error: {ex.Message}";
                Debug.LogError($"[FightGGPORunner] {ex}");
                StopSession();
                return false;
            }
        }

        public bool StartGGPOOnline(int localPlayerIndex, ushort localPort, string remoteIp, ushort remotePort)
        {
            return StartGGPOOnline(P1CharacterId, P2CharacterId, localPlayerIndex, localPort, remoteIp, remotePort);
        }

        public void ResetMatch()
        {
            StartCurrentMode();
        }

        public void StopSession()
        {
            _sessionActive = false;
            _localPlayerHandle = GGPO.INVALID_HANDLE;
            _remotePlayerHandle = GGPO.INVALID_HANDLE;
            _syncHistory.Clear();

            try
            {
                if (GGPO.Session.IsStarted())
                {
                    GGPO.Session.CloseSession();
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[FightGGPORunner] CloseSession warning: {ex.Message}");
            }
        }

        private void Update()
        {
            if (!_sessionActive) return;

            if (IsPaused && Mode != FightSessionMode.GGPOOnline)
            {
                _accumulator = 0f;
                return;
            }

            if (Mode == FightSessionMode.GGPOOnline && GGPO.Session.IsStarted())
            {
                GGPO.Session.Idle(0);
                _statsTimer += Time.unscaledDeltaTime;
                if (_statsTimer >= 0.5f && _remotePlayerHandle != GGPO.INVALID_HANDLE)
                {
                    _statsTimer = 0f;
                    if (GGPO.SUCCEEDED(GGPO.Session.GetNetworkStats(_remotePlayerHandle, out var stats)))
                    {
                        LastPingMs = stats.ping;
                        LocalFramesBehind = stats.local_frames_behind;
                    }
                }
            }

            _accumulator += Mathf.Min(Time.unscaledDeltaTime, FIXED_STEP * MAX_FRAME_STEPS_PER_UPDATE);
            int steps = 0;

            while (_accumulator >= FIXED_STEP && steps < MAX_FRAME_STEPS_PER_UPDATE)
            {
                _accumulator -= FIXED_STEP;
                steps++;

                if (Mode == FightSessionMode.GGPOOnline && _framesAhead > 0)
                {
                    _framesAhead--;
                    continue;
                }

                TickOneFrame();
            }
        }

        private void TickOneFrame()
        {
            if (Mode == FightSessionMode.VsCPU)
            {
                long p1 = FightInputReader.ReadPlayer1Input();
                long p2 = FightAIController.ComputeInput(in _state, 1, CpuDifficulty);
                FightSimulation.Step(ref _state, p1, p2);
                return;
            }

            if (Mode == FightSessionMode.Local2P)
            {
                long p1 = FightInputReader.ReadPlayer1Input();
                long p2 = FightInputReader.ReadPlayer2Input();
                FightSimulation.Step(ref _state, p1, p2);
                return;
            }

            if (Mode == FightSessionMode.RollbackSyncTest)
            {
                TickSyncTestFrame();
                return;
            }

            if (!GGPO.Session.IsStarted() || _localPlayerHandle == GGPO.INVALID_HANDLE) return;

            long localInput = IsPaused ? 0 : FightInputReader.ReadPlayer1Input();
            int addResult = GGPO.Session.AddLocalInput(_localPlayerHandle, localInput);
            if (!GGPO.SUCCEEDED(addResult)) return;

            try
            {
                long[] inputs = GGPO.Session.SynchronizeInput(2, out int disconnectFlags);
                long p1Input = (disconnectFlags & (1 << 0)) != 0 ? 0 : inputs[0];
                long p2Input = (disconnectFlags & (1 << 1)) != 0 ? 0 : inputs[1];
                FightSimulation.Step(ref _state, p1Input, p2Input);
                GGPO.Session.AdvanceFrame();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[FightGGPORunner] SynchronizeInput skipped: {ex.Message}");
            }
        }

        private void TickSyncTestFrame()
        {
            long p1 = FightInputReader.ReadPlayer1Input();
            long p2 = SyncTestUseCpuP2
                ? FightAIController.ComputeInput(in _state, 1, CpuDifficulty)
                : FightInputReader.ReadPlayer2Input();

            var preData = _state.Serialize(out _);
            byte[] preBytes = preData.ToArray();
            preData.Dispose();

            _syncHistory.Enqueue(new SyncSnapshot
            {
                StateBytes = preBytes,
                P1Input = p1,
                P2Input = p2
            });

            FightSimulation.Step(ref _state, p1, p2);
            int expectedChecksum = _state.ComputeChecksum();

            int depth = Mathf.Max(1, SyncTestRollbackFrames);
            if (_syncHistory.Count > depth)
            {
                SyncSnapshot oldest = _syncHistory.Dequeue();
                var replay = new FightGameState();
                var nativeOld = new NativeArray<byte>(oldest.StateBytes, Allocator.Temp);
                replay.Deserialize(nativeOld);
                nativeOld.Dispose();

                FightSimulation.Step(ref replay, oldest.P1Input, oldest.P2Input);
                foreach (var snap in _syncHistory)
                {
                    FightSimulation.Step(ref replay, snap.P1Input, snap.P2Input);
                }

                RollbackCount++;
                int replayChecksum = replay.ComputeChecksum();
                if (replayChecksum == expectedChecksum)
                {
                    SyncTestChecksPassed++;
                    StatusText = $"SyncTest OK ({SyncTestChecksPassed} checks, 0 desync, {depth}f rollback)";
                }
                else
                {
                    SyncTestDesyncDetected = true;
                    StatusText = $"DESYNC at frame {_state.FrameNumber}! {expectedChecksum:X8} != {replayChecksum:X8}";
                    Debug.LogError($"[FightGGPORunner] {StatusText}");
                }
            }
        }

        private static void OnGGPOLog(string text)
        {
            Debug.Log($"[GGPO] {text}");
        }

        private bool OnBeginGame(string name) { StatusText = $"GGPO BeginGame: {name}"; return true; }

        private bool OnAdvanceFrame(int flags)
        {
            RollbackCount++;
            long[] inputs = GGPO.Session.SynchronizeInput(2, out int disconnectFlags);
            long p1Input = (disconnectFlags & (1 << 0)) != 0 ? 0 : inputs[0];
            long p2Input = (disconnectFlags & (1 << 1)) != 0 ? 0 : inputs[1];
            FightSimulation.Step(ref _state, p1Input, p2Input);
            GGPO.Session.AdvanceFrame();
            return true;
        }

        private bool OnSaveGameState(out NativeArray<byte> data, out int checksum, int frame)
        {
            data = _state.Serialize(out checksum);
            return true;
        }

        private bool OnLoadGameState(NativeArray<byte> data)
        {
            _state.Deserialize(data);
            return true;
        }

        private bool OnLogGameState(string filename, NativeArray<byte> data) => true;

        private void OnFreeBuffer(NativeArray<byte> data)
        {
            if (data.IsCreated) data.Dispose();
        }

        private bool OnEventConnectedToPeer(int player) { StatusText = $"Connected to P{player + 1}, syncing..."; return true; }
        private bool OnEventSynchronizingWithPeer(int player, int count, int total) { StatusText = $"Syncing P{player + 1} ({count}/{total})..."; return true; }
        private bool OnEventSynchronizedWithPeer(int player) { StatusText = $"Synchronized with P{player + 1}!"; return true; }
        private bool OnEventRunning() { StatusText = $"GGPO Online Running (P{LocalPlayerIndex + 1})"; return true; }
        private bool OnEventConnectionInterrupted(int player, int timeout) { StatusText = $"Interrupted P{player + 1} ({timeout}ms)"; return true; }
        private bool OnEventConnectionResumed(int player) { StatusText = $"Resumed P{player + 1}"; return true; }
        private bool OnEventDisconnectedFromPeer(int player) { StatusText = $"Disconnected P{player + 1}"; return true; }
        private bool OnEventTimesync(int framesAhead) { _framesAhead = framesAhead; return true; }

        private void OnDestroy() => StopSession();
        private void OnApplicationQuit() => StopSession();
    }
}
