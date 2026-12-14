using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using UnityEngine;
using FightingGame.Simulation;

namespace FightingGame.WebJoystick
{
    public struct WebHudSnapshot
    {
        public bool InMatch;
        public bool IsPaused;
        public int RoundNumber;
        public int TimerSeconds;
        public string P1Name;
        public int P1Hp;
        public int P1MaxHp;
        public int P1Ult;
        public int P1Wins;
        public string P2Name;
        public int P2Hp;
        public int P2MaxHp;
        public int P2Ult;
        public int P2Wins;
        public bool IsKo;
        public int HitEventId;
        public int HitTargetSlot; // -1 none, 0 P1 hit, 1 P2 hit
    }

    /// <summary>
    /// Self-contained single-port HTTP + RFC 6455 WebSocket server inside Unity.
    /// Serves the mobile Web Joystick UI and receives ultra-low-latency 8-way + action inputs
    /// directly into FightInputReader for both Player 1 and Player 2 — no admin rights or external server needed.
    /// </summary>
    public class WebJoystickServer : MonoBehaviour
    {
        public const int DEFAULT_PORT = 8787;
        private const int MAX_PORT_ATTEMPTS = 12;
        private const string WS_GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

        public static WebJoystickServer Instance { get; private set; }

        public bool IsRunning { get; private set; }
        public int Port { get; private set; } = DEFAULT_PORT;
        public string LastError { get; private set; } = string.Empty;
        public int SelectedIpIndex { get; private set; }
        public IReadOnlyList<string> AvailableIps => _availableIps;
        public string CurrentIp => _availableIps.Count > 0
            ? _availableIps[Mathf.Clamp(SelectedIpIndex, 0, _availableIps.Count - 1)]
            : "127.0.0.1";

        private readonly List<string> _availableIps = new List<string>();
        private readonly object _slotLock = new object();
        private readonly ClientSession[] _slots = new ClientSession[2];

        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _stopRequested;
        private byte[] _controllerHtmlBytes;
        private string _latestHudJson = "{\"t\":\"hud\",\"inMatch\":false}";
        private float _lastHudPushTime;

        private sealed class ClientSession
        {
            public readonly TcpClient Tcp;
            public readonly NetworkStream Stream;
            public readonly object WriteLock = new object();
            public volatile int SlotIndex; // 0 = P1, 1 = P2
            public volatile string DeviceName;
            public volatile bool Closed;
            public long ConnectedUtcTicks;

            public ClientSession(TcpClient tcp, NetworkStream stream, int slotIndex, string deviceName)
            {
                Tcp = tcp;
                Stream = stream;
                SlotIndex = slotIndex;
                DeviceName = deviceName;
                ConnectedUtcTicks = DateTime.UtcNow.Ticks;
            }
        }

        public static WebJoystickServer EnsureInstance()
        {
            if (Instance != null) return Instance;
            var existing = FindAnyObjectByType<WebJoystickServer>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }

            var go = new GameObject("WebJoystickServer");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<WebJoystickServer>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.runInBackground = true;

            LoadControllerHtml();
#if UNITY_WEBGL && !UNITY_EDITOR
            IsRunning = false;
            LastError = "Web Joystick QR hanya tersedia di versi Desktop.";
#else
            RefreshNetworkIps();
            StartServer();
#endif
        }

        private void LoadControllerHtml()
        {
            TextAsset asset = Resources.Load<TextAsset>("WebJoystick/controller");
            if (asset != null && !string.IsNullOrEmpty(asset.text))
            {
                _controllerHtmlBytes = Encoding.UTF8.GetBytes(asset.text);
            }
            else
            {
                string fallback = "<!DOCTYPE html><html><body style='background:#0c0914;color:#fff;font-family:sans-serif;text-align:center;padding:40px'><h2>Hantam Letup Controller</h2><p>File Resources/WebJoystick/controller.txt tidak ditemukan.</p></body></html>";
                _controllerHtmlBytes = Encoding.UTF8.GetBytes(fallback);
                Debug.LogWarning("[WebJoystickServer] Could not load Resources/WebJoystick/controller.txt");
            }
        }

        public void RefreshNetworkIps()
        {
            string prevIp = _availableIps.Count > 0 && SelectedIpIndex < _availableIps.Count
                ? _availableIps[SelectedIpIndex]
                : null;

            var scored = new List<(string ip, int score)>();

            try
            {
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus != OperationalStatus.Up) continue;
                    if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    {
                        continue;
                    }

                    string desc = ((nic.Name ?? "") + " " + (nic.Description ?? "")).ToLowerInvariant();
                    bool looksVirtual = desc.Contains("virtual") || desc.Contains("vmware") ||
                                        desc.Contains("vbox") || desc.Contains("hyper-v") ||
                                        desc.Contains("wsl") || desc.Contains("vethernet") ||
                                        desc.Contains("docker") || desc.Contains("loopback") ||
                                        desc.Contains("bluetooth") || desc.Contains("tailscale") ||
                                        desc.Contains("zerotier") || desc.Contains("hamachi") ||
                                        desc.Contains("radmin") || desc.Contains("tap-");

                    IPInterfaceProperties ipProps = nic.GetIPProperties();
                    bool hasGateway = ipProps.GatewayAddresses != null && ipProps.GatewayAddresses.Count > 0;

                    foreach (UnicastIPAddressInformation uni in ipProps.UnicastAddresses)
                    {
                        if (uni.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        if (IPAddress.IsLoopback(uni.Address)) continue;

                        string ipStr = uni.Address.ToString();
                        if (ipStr.StartsWith("169.254.")) continue; // APIPA link-local

                        int score = 0;
                        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) score += 50;
                        else if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet) score += 40;
                        if (hasGateway) score += 35;
                        if (ipStr.StartsWith("192.168.")) score += 25;
                        else if (ipStr.StartsWith("10.")) score += 18;
                        else if (ipStr.StartsWith("172.")) score += 12;
                        if (looksVirtual) score -= 80;

                        scored.Add((ipStr, score));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[WebJoystickServer] IP discovery fallback: {ex.Message}");
            }

            scored.Sort((a, b) => b.score.CompareTo(a.score));

            _availableIps.Clear();
            var seen = new HashSet<string>();
            for (int i = 0; i < scored.Count; i++)
            {
                if (seen.Add(scored[i].ip))
                {
                    _availableIps.Add(scored[i].ip);
                }
            }

            if (_availableIps.Count == 0)
            {
                _availableIps.Add("127.0.0.1");
            }
            else if (!seen.Contains("127.0.0.1"))
            {
                _availableIps.Add("127.0.0.1");
            }

            if (!string.IsNullOrEmpty(prevIp))
            {
                int idx = _availableIps.IndexOf(prevIp);
                SelectedIpIndex = idx >= 0 ? idx : 0;
            }
            else
            {
                SelectedIpIndex = 0;
            }
        }

        public void CycleIp()
        {
            if (_availableIps.Count <= 1) return;
            SelectedIpIndex = (SelectedIpIndex + 1) % _availableIps.Count;
        }

        public string GetControllerUrl(int playerSlot1Based)
        {
            int p = Mathf.Clamp(playerSlot1Based, 1, 2);
            return $"http://{CurrentIp}:{Port}/?p={p}";
        }

        public bool IsSlotConnected(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex > 1) return false;
            lock (_slotLock)
            {
                ClientSession s = _slots[slotIndex];
                return s != null && !s.Closed;
            }
        }

        public int ConnectedCount
        {
            get
            {
                int c = 0;
                if (IsSlotConnected(0)) c++;
                if (IsSlotConnected(1)) c++;
                return c;
            }
        }

        public string GetSlotDeviceName(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex > 1) return string.Empty;
            lock (_slotLock)
            {
                ClientSession s = _slots[slotIndex];
                return (s != null && !s.Closed) ? s.DeviceName : string.Empty;
            }
        }

        public long GetSlotInputMask(int slotIndex)
        {
            return slotIndex == 0 ? FightInputReader.WebP1Input : FightInputReader.WebP2Input;
        }

        public void DisconnectSlot(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex > 1) return;
            ClientSession toClose;
            lock (_slotLock)
            {
                toClose = _slots[slotIndex];
                _slots[slotIndex] = null;
            }
            FightInputReader.SetWebInput(slotIndex, 0L);
            CloseSessionQuietly(toClose);
        }

        public void PublishHudState(in WebHudSnapshot snap, bool forceImmediate = false)
        {
            if (!IsRunning) return;
            float now = Time.unscaledTime;
            if (!forceImmediate && now - _lastHudPushTime < 0.08f) return; // ~12.5 Hz max
            _lastHudPushTime = now;

            if (ConnectedCount == 0) return;

            string json = BuildHudJson(in snap);
            if (!forceImmediate && json == _latestHudJson) return;
            _latestHudJson = json;

            BroadcastText(json);
        }

        private static string BuildHudJson(in WebHudSnapshot s)
        {
            var sb = new StringBuilder(256);
            sb.Append("{\"t\":\"hud\",\"inMatch\":");
            sb.Append(s.InMatch ? "true" : "false");
            sb.Append(",\"paused\":");
            sb.Append(s.IsPaused ? "true" : "false");
            sb.Append(",\"round\":");
            sb.Append(s.RoundNumber);
            sb.Append(",\"timer\":");
            sb.Append(s.TimerSeconds);
            sb.Append(",\"ko\":");
            sb.Append(s.IsKo ? "true" : "false");
            sb.Append(",\"hitId\":");
            sb.Append(s.HitEventId);
            sb.Append(",\"hitSlot\":");
            sb.Append(s.HitTargetSlot);
            sb.Append(",\"p1\":{\"name\":\"");
            sb.Append(EscapeJson(s.P1Name ?? "P1"));
            sb.Append("\",\"hp\":");
            sb.Append(s.P1Hp);
            sb.Append(",\"maxHp\":");
            sb.Append(Math.Max(1, s.P1MaxHp));
            sb.Append(",\"ult\":");
            sb.Append(s.P1Ult);
            sb.Append(",\"wins\":");
            sb.Append(s.P1Wins);
            sb.Append("},\"p2\":{\"name\":\"");
            sb.Append(EscapeJson(s.P2Name ?? "P2"));
            sb.Append("\",\"hp\":");
            sb.Append(s.P2Hp);
            sb.Append(",\"maxHp\":");
            sb.Append(Math.Max(1, s.P2MaxHp));
            sb.Append(",\"ult\":");
            sb.Append(s.P2Ult);
            sb.Append(",\"wins\":");
            sb.Append(s.P2Wins);
            sb.Append("}}");
            return sb.ToString();
        }

        private void StartServer()
        {
            if (IsRunning) return;
            _stopRequested = false;
            LastError = string.Empty;

            for (int attempt = 0; attempt < MAX_PORT_ATTEMPTS; attempt++)
            {
                int candidatePort = DEFAULT_PORT + attempt;
                try
                {
                    var listener = new TcpListener(IPAddress.Any, candidatePort);
                    listener.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                    listener.Start();
                    _listener = listener;
                    Port = candidatePort;
                    IsRunning = true;

                    _acceptThread = new Thread(AcceptLoop)
                    {
                        IsBackground = true,
                        Name = "WebJoystickAcceptThread"
                    };
                    _acceptThread.Start();

                    Debug.Log($"[WebJoystickServer] Listening on http://{CurrentIp}:{Port}/ (P1: ?p=1, P2: ?p=2)");
                    return;
                }
                catch (SocketException ex)
                {
                    LastError = $"Port {candidatePort} busy: {ex.Message}";
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    break;
                }
            }

            Debug.LogError($"[WebJoystickServer] Failed to start server: {LastError}");
        }

        private void StopServer()
        {
            _stopRequested = true;
            IsRunning = false;

            try { _listener?.Stop(); } catch { }
            _listener = null;

            lock (_slotLock)
            {
                for (int i = 0; i < 2; i++)
                {
                    CloseSessionQuietly(_slots[i]);
                    _slots[i] = null;
                }
            }

            FightInputReader.ClearWebInputs();
        }

        private void AcceptLoop()
        {
            while (!_stopRequested)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    client.NoDelay = true;
                    ThreadPool.QueueUserWorkItem(HandleClientWorker, client);
                }
                catch (SocketException)
                {
                    if (_stopRequested) break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (!_stopRequested)
                    {
                        Debug.LogWarning($"[WebJoystickServer] Accept error: {ex.Message}");
                    }
                }
            }
        }

        private void HandleClientWorker(object stateObj)
        {
            var client = (TcpClient)stateObj;
            NetworkStream stream = null;
            try
            {
                client.ReceiveTimeout = 6000;
                client.SendTimeout = 5000;
                stream = client.GetStream();

                if (!ReadHttpRequest(stream, out string method, out string target, out Dictionary<string, string> headers, out byte[] bodyBytes))
                {
                    client.Close();
                    return;
                }

                // Check for WebSocket upgrade
                if (headers.TryGetValue("upgrade", out string upgrade) &&
                    upgrade.IndexOf("websocket", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    headers.TryGetValue("sec-websocket-key", out string wsKey))
                {
                    client.ReceiveTimeout = 0; // Keep open for real-time input
                    HandleWebSocketClient(client, stream, target, headers, wsKey.Trim());
                    return;
                }

                // Standard HTTP requests
                string path = StripQuery(target);
                if (method == "GET" && (path == "/" || path == "/index.html"))
                {
                    SendHttpResponse(stream, "200 OK", "text/html; charset=utf-8", _controllerHtmlBytes);
                }
                else if (method == "GET" && path == "/api/info")
                {
                    string infoJson = $"{{\"ok\":true,\"port\":{Port},\"p1\":{(IsSlotConnected(0) ? "true" : "false")},\"p2\":{(IsSlotConnected(1) ? "true" : "false")}}}";
                    SendHttpResponse(stream, "200 OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(infoJson));
                }
                else if (method == "POST" && path == "/api/input")
                {
                    string bodyText = bodyBytes != null ? Encoding.UTF8.GetString(bodyBytes) : string.Empty;
                    int slot = ParseIntField(bodyText, "slot", 1) - 1;
                    long mask = ParseLongField(bodyText, "m", 0);
                    if (slot == 0 || slot == 1)
                    {
                        FightInputReader.SetWebInput(slot, mask);
                    }
                    SendHttpResponse(stream, "200 OK", "application/json", Encoding.UTF8.GetBytes("{\"ok\":true}"));
                }
                else if (method == "GET" && path == "/favicon.ico")
                {
                    SendHttpResponse(stream, "204 No Content", "image/x-icon", Array.Empty<byte>());
                }
                else
                {
                    SendHttpResponse(stream, "404 Not Found", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Not Found"));
                }

                client.Close();
            }
            catch
            {
                try { client.Close(); } catch { }
            }
        }

        private void HandleWebSocketClient(
            TcpClient client,
            NetworkStream stream,
            string target,
            Dictionary<string, string> headers,
            string wsKey)
        {
            // Complete RFC 6455 opening handshake
            string acceptKey;
            using (var sha1 = SHA1.Create())
            {
                byte[] hash = sha1.ComputeHash(Encoding.ASCII.GetBytes(wsKey + WS_GUID));
                acceptKey = Convert.ToBase64String(hash);
            }

            string handshake =
                "HTTP/1.1 101 Switching Protocols\r\n" +
                "Upgrade: websocket\r\n" +
                "Connection: Upgrade\r\n" +
                $"Sec-WebSocket-Accept: {acceptKey}\r\n\r\n";
            byte[] handshakeBytes = Encoding.ASCII.GetBytes(handshake);
            stream.Write(handshakeBytes, 0, handshakeBytes.Length);
            stream.Flush();

            int requestedSlot = ParseQueryInt(target, "p", 0); // 1 or 2, 0 = auto
            string ua = headers.TryGetValue("user-agent", out string uaVal) ? GuessDeviceName(uaVal) : "Mobile Web";
            int assignedSlot = AssignSlot(client, stream, requestedSlot, ua, out ClientSession session);

            try
            {
                SendWebSocketText(session, $"{{\"t\":\"welcome\",\"slot\":{assignedSlot + 1}}}");
                SendWebSocketText(session, _latestHudJson);

                var msgBuffer = new MemoryStream();
                while (!_stopRequested && !session.Closed)
                {
                    if (!ReadWebSocketFrame(stream, out int opcode, out bool fin, out byte[] payload))
                    {
                        break;
                    }

                    if (opcode == 0x8) // Close
                    {
                        SendWebSocketControl(session, 0x8, Array.Empty<byte>());
                        break;
                    }
                    if (opcode == 0x9) // Ping
                    {
                        SendWebSocketControl(session, 0xA, payload);
                        continue;
                    }
                    if (opcode == 0xA) // Pong
                    {
                        continue;
                    }

                    if (opcode == 0x1 || opcode == 0x0) // Text or Continuation
                    {
                        if (opcode == 0x1) msgBuffer.SetLength(0);
                        if (payload.Length > 0) msgBuffer.Write(payload, 0, payload.Length);
                        if (msgBuffer.Length > 8192)
                        {
                            msgBuffer.SetLength(0);
                            continue;
                        }

                        if (fin)
                        {
                            string text = Encoding.UTF8.GetString(msgBuffer.GetBuffer(), 0, (int)msgBuffer.Length);
                            msgBuffer.SetLength(0);
                            ProcessWebSocketMessage(session, text);
                        }
                    }
                }
            }
            catch
            {
                // Disconnected
            }
            finally
            {
                ReleaseSession(session);
            }
        }

        private int AssignSlot(TcpClient tcp, NetworkStream stream, int requestedSlot1Based, string deviceName, out ClientSession newSession)
        {
            ClientSession replaced = null;
            int slotIndex;

            lock (_slotLock)
            {
                if (requestedSlot1Based == 1 || requestedSlot1Based == 2)
                {
                    slotIndex = requestedSlot1Based - 1;
                }
                else
                {
                    // Auto-assign first free slot, default P1
                    if (_slots[0] == null || _slots[0].Closed) slotIndex = 0;
                    else if (_slots[1] == null || _slots[1].Closed) slotIndex = 1;
                    else slotIndex = 0;
                }

                replaced = _slots[slotIndex];
                newSession = new ClientSession(tcp, stream, slotIndex, deviceName);
                _slots[slotIndex] = newSession;
            }

            FightInputReader.SetWebInput(slotIndex, 0L);
            if (replaced != null)
            {
                CloseSessionQuietly(replaced);
            }
            return slotIndex;
        }

        private void SwitchSessionSlot(ClientSession session, int targetSlot1Based)
        {
            int newSlot = Mathf.Clamp(targetSlot1Based, 1, 2) - 1;
            if (session.SlotIndex == newSlot)
            {
                SendWebSocketText(session, $"{{\"t\":\"welcome\",\"slot\":{newSlot + 1}}}");
                return;
            }

            ClientSession replaced = null;
            int oldSlot = session.SlotIndex;

            lock (_slotLock)
            {
                if (_slots[oldSlot] == session)
                {
                    _slots[oldSlot] = null;
                }
                replaced = _slots[newSlot];
                session.SlotIndex = newSlot;
                _slots[newSlot] = session;
            }

            FightInputReader.SetWebInput(oldSlot, 0L);
            FightInputReader.SetWebInput(newSlot, 0L);
            if (replaced != null && replaced != session)
            {
                CloseSessionQuietly(replaced);
            }

            SendWebSocketText(session, $"{{\"t\":\"welcome\",\"slot\":{newSlot + 1}}}");
            SendWebSocketText(session, _latestHudJson);
        }

        private void ReleaseSession(ClientSession session)
        {
            if (session == null) return;
            session.Closed = true;

            int slot = session.SlotIndex;
            bool wasActive = false;
            lock (_slotLock)
            {
                if (slot >= 0 && slot <= 1 && _slots[slot] == session)
                {
                    _slots[slot] = null;
                    wasActive = true;
                }
            }

            if (wasActive)
            {
                FightInputReader.SetWebInput(slot, 0L);
            }
            CloseSessionQuietly(session);
        }

        private void ProcessWebSocketMessage(ClientSession session, string msg)
        {
            if (string.IsNullOrEmpty(msg)) return;

            // Fast path: raw numeric bitmask ("in:17") or JSON ({"t":"in","m":17})
            if (msg.StartsWith("i:"))
            {
                if (long.TryParse(msg.Substring(2), out long rawMask))
                {
                    FightInputReader.SetWebInput(session.SlotIndex, rawMask);
                }
                return;
            }

            string type = ParseStringField(msg, "t");
            switch (type)
            {
                case "in":
                    long mask = ParseLongField(msg, "m", 0L);
                    FightInputReader.SetWebInput(session.SlotIndex, mask);
                    break;

                case "ping":
                    long ts = ParseLongField(msg, "ts", 0L);
                    SendWebSocketText(session, $"{{\"t\":\"pong\",\"ts\":{ts}}}");
                    break;

                case "slot":
                    int reqSlot = ParseIntField(msg, "s", session.SlotIndex + 1);
                    SwitchSessionSlot(session, reqSlot);
                    break;

                case "cmd":
                    string cmd = ParseStringField(msg, "c");
                    if (cmd == "pause")
                    {
                        FightInputReader.RequestWebPauseToggle();
                    }
                    break;

                case "name":
                    string devName = ParseStringField(msg, "n");
                    if (!string.IsNullOrEmpty(devName))
                    {
                        session.DeviceName = devName.Length > 20 ? devName.Substring(0, 20) : devName;
                    }
                    break;
            }
        }

        private void BroadcastText(string text)
        {
            ClientSession s0, s1;
            lock (_slotLock)
            {
                s0 = _slots[0];
                s1 = _slots[1];
            }

            if (s0 != null && !s0.Closed) SendWebSocketText(s0, text);
            if (s1 != null && !s1.Closed) SendWebSocketText(s1, text);
        }

        private static void SendWebSocketText(ClientSession session, string text)
        {
            if (session == null || session.Closed) return;
            byte[] payload = Encoding.UTF8.GetBytes(text);
            SendWebSocketFrame(session, 0x1, payload);
        }

        private static void SendWebSocketControl(ClientSession session, byte opcode, byte[] payload)
        {
            if (session == null || session.Closed) return;
            SendWebSocketFrame(session, opcode, payload ?? Array.Empty<byte>());
        }

        private static void SendWebSocketFrame(ClientSession session, byte opcode, byte[] payload)
        {
            try
            {
                int len = payload.Length;
                int headerLen = len < 126 ? 2 : (len <= ushort.MaxValue ? 4 : 10);
                byte[] frame = new byte[headerLen + len];
                frame[0] = (byte)(0x80 | (opcode & 0x0F));

                if (len < 126)
                {
                    frame[1] = (byte)len;
                }
                else if (len <= ushort.MaxValue)
                {
                    frame[1] = 126;
                    frame[2] = (byte)((len >> 8) & 0xFF);
                    frame[3] = (byte)(len & 0xFF);
                }
                else
                {
                    frame[1] = 127;
                    long longLen = len;
                    for (int i = 0; i < 8; i++)
                    {
                        frame[2 + i] = (byte)((longLen >> (56 - i * 8)) & 0xFF);
                    }
                }

                if (len > 0)
                {
                    Buffer.BlockCopy(payload, 0, frame, headerLen, len);
                }

                lock (session.WriteLock)
                {
                    if (session.Closed) return;
                    session.Stream.Write(frame, 0, frame.Length);
                    session.Stream.Flush();
                }
            }
            catch
            {
                session.Closed = true;
            }
        }

        private static bool ReadWebSocketFrame(NetworkStream stream, out int opcode, out bool fin, out byte[] payload)
        {
            opcode = 0;
            fin = false;
            payload = Array.Empty<byte>();

            byte[] hdr = new byte[2];
            if (!ReadExact(stream, hdr, 0, 2)) return false;

            fin = (hdr[0] & 0x80) != 0;
            opcode = hdr[0] & 0x0F;
            bool masked = (hdr[1] & 0x80) != 0;
            long payloadLen = hdr[1] & 0x7F;

            if (payloadLen == 126)
            {
                byte[] ext = new byte[2];
                if (!ReadExact(stream, ext, 0, 2)) return false;
                payloadLen = (ext[0] << 8) | ext[1];
            }
            else if (payloadLen == 127)
            {
                byte[] ext = new byte[8];
                if (!ReadExact(stream, ext, 0, 8)) return false;
                payloadLen = 0;
                for (int i = 0; i < 8; i++)
                {
                    payloadLen = (payloadLen << 8) | ext[i];
                }
            }

            if (payloadLen < 0 || payloadLen > 65536) return false;

            byte[] maskKey = null;
            if (masked)
            {
                maskKey = new byte[4];
                if (!ReadExact(stream, maskKey, 0, 4)) return false;
            }

            payload = new byte[payloadLen];
            if (payloadLen > 0 && !ReadExact(stream, payload, 0, (int)payloadLen)) return false;

            if (masked && maskKey != null)
            {
                for (int i = 0; i < payload.Length; i++)
                {
                    payload[i] ^= maskKey[i & 3];
                }
            }

            return true;
        }

        private static bool ReadHttpRequest(
            NetworkStream stream,
            out string method,
            out string target,
            out Dictionary<string, string> headers,
            out byte[] body)
        {
            method = string.Empty;
            target = "/";
            headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            body = Array.Empty<byte>();

            var buf = new byte[16384];
            int total = 0;
            int headerEnd = -1;

            while (total < buf.Length)
            {
                int read = stream.Read(buf, total, buf.Length - total);
                if (read <= 0) return false;
                total += read;

                headerEnd = FindHeaderEnd(buf, total);
                if (headerEnd >= 0) break;
            }

            if (headerEnd < 0) return false;

            string headerText = Encoding.ASCII.GetString(buf, 0, headerEnd);
            string[] lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length == 0) return false;

            string[] reqParts = lines[0].Split(' ');
            if (reqParts.Length < 2) return false;
            method = reqParts[0].ToUpperInvariant();
            target = reqParts[1];

            for (int i = 1; i < lines.Length; i++)
            {
                int colon = lines[i].IndexOf(':');
                if (colon <= 0) continue;
                string key = lines[i].Substring(0, colon).Trim();
                string val = lines[i].Substring(colon + 1).Trim();
                headers[key] = val;
            }

            if (headers.TryGetValue("content-length", out string clStr) &&
                int.TryParse(clStr, out int contentLen) &&
                contentLen > 0 && contentLen <= 4096)
            {
                body = new byte[contentLen];
                int bodyStart = headerEnd + 4;
                int alreadyRead = Math.Min(contentLen, total - bodyStart);
                if (alreadyRead > 0)
                {
                    Buffer.BlockCopy(buf, bodyStart, body, 0, alreadyRead);
                }
                if (alreadyRead < contentLen)
                {
                    if (!ReadExact(stream, body, alreadyRead, contentLen - alreadyRead)) return false;
                }
            }

            return true;
        }

        private static int FindHeaderEnd(byte[] buf, int len)
        {
            for (int i = 0; i <= len - 4; i++)
            {
                if (buf[i] == '\r' && buf[i + 1] == '\n' && buf[i + 2] == '\r' && buf[i + 3] == '\n')
                {
                    return i;
                }
            }
            return -1;
        }

        private static bool ReadExact(NetworkStream stream, byte[] buf, int offset, int count)
        {
            int remaining = count;
            while (remaining > 0)
            {
                int read = stream.Read(buf, offset, remaining);
                if (read <= 0) return false;
                offset += read;
                remaining -= read;
            }
            return true;
        }

        private static void SendHttpResponse(NetworkStream stream, string status, string contentType, byte[] body)
        {
            string header =
                $"HTTP/1.1 {status}\r\n" +
                $"Content-Type: {contentType}\r\n" +
                $"Content-Length: {body.Length}\r\n" +
                "Cache-Control: no-store\r\n" +
                "Access-Control-Allow-Origin: *\r\n" +
                "Connection: close\r\n\r\n";
            byte[] headerBytes = Encoding.ASCII.GetBytes(header);
            stream.Write(headerBytes, 0, headerBytes.Length);
            if (body.Length > 0)
            {
                stream.Write(body, 0, body.Length);
            }
            stream.Flush();
        }

        private static void CloseSessionQuietly(ClientSession session)
        {
            if (session == null) return;
            session.Closed = true;
            try { session.Tcp.Close(); } catch { }
        }

        private static string StripQuery(string target)
        {
            int q = target.IndexOf('?');
            return q >= 0 ? target.Substring(0, q) : target;
        }

        private static int ParseQueryInt(string target, string key, int defaultValue)
        {
            int q = target.IndexOf('?');
            if (q < 0) return defaultValue;
            string query = target.Substring(q + 1);
            string[] pairs = query.Split('&');
            for (int i = 0; i < pairs.Length; i++)
            {
                int eq = pairs[i].IndexOf('=');
                if (eq <= 0) continue;
                if (string.Equals(pairs[i].Substring(0, eq), key, StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(pairs[i].Substring(eq + 1), out int val)) return val;
                }
            }
            return defaultValue;
        }

        private static string ParseStringField(string json, string key)
        {
            string token = $"\"{key}\"";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return string.Empty;
            int colon = json.IndexOf(':', idx + token.Length);
            if (colon < 0) return string.Empty;
            int q1 = json.IndexOf('"', colon + 1);
            if (q1 < 0) return string.Empty;
            int q2 = json.IndexOf('"', q1 + 1);
            if (q2 < 0) return string.Empty;
            return json.Substring(q1 + 1, q2 - q1 - 1);
        }

        private static long ParseLongField(string json, string key, long fallback)
        {
            string token = $"\"{key}\"";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return fallback;
            int colon = json.IndexOf(':', idx + token.Length);
            if (colon < 0) return fallback;

            int start = colon + 1;
            while (start < json.Length && (json[start] == ' ' || json[start] == '\"')) start++;
            int end = start;
            while (end < json.Length && (char.IsDigit(json[end]) || (end == start && json[end] == '-'))) end++;

            if (end > start && long.TryParse(json.Substring(start, end - start), out long val))
            {
                return val;
            }
            return fallback;
        }

        private static int ParseIntField(string json, string key, int fallback)
        {
            return (int)ParseLongField(json, key, fallback);
        }

        private static string GuessDeviceName(string ua)
        {
            if (string.IsNullOrEmpty(ua)) return "HP Controller";
            string u = ua.ToLowerInvariant();
            if (u.Contains("iphone")) return "iPhone";
            if (u.Contains("ipad")) return "iPad";
            if (u.Contains("samsung") || u.Contains("sm-")) return "Samsung";
            if (u.Contains("xiaomi") || u.Contains("redmi") || u.Contains("poco")) return "Xiaomi";
            if (u.Contains("oppo") || u.Contains("realme")) return "OPPO / Realme";
            if (u.Contains("vivo")) return "Vivo";
            if (u.Contains("pixel")) return "Google Pixel";
            if (u.Contains("android")) return "Android";
            if (u.Contains("windows")) return "PC Browser";
            if (u.Contains("macintosh")) return "Mac Browser";
            return "Web Browser";
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                StopServer();
                Instance = null;
            }
        }

        private void OnApplicationQuit()
        {
            StopServer();
        }
    }
}
