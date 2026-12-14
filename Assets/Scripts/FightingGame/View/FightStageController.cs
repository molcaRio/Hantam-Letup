using UnityEngine;
using UnityEngine.SceneManagement;
using FightingGame.Netcode;
using FightingGame.Simulation;
using FightingGame.WebJoystick;

namespace FightingGame.View
{
    [RequireComponent(typeof(FightGGPORunner))]
    public class FightStageController : MonoBehaviour
    {
        private const float INV_SCALE = 1f / FightGameState.FIXED_SCALE;
        private const float BG_WORLD_W = 21.60f;
        private const float BG_WORLD_H = 12.15f;
        private const float BG_WORLD_Y = 3.25f;

        public FightGGPORunner Runner;
        public FighterView P1View;
        public FighterView P2View;
        public Camera MainCam;
        public StageDestructionController Destruction;
        public bool ShowHitboxes = false;
        public bool InCharacterSelect = true;
        public bool IsPaused { get; private set; }
        public PauseMenuUI PauseMenu => _pauseMenuUI;

        private int _p1Pick = 0;
        private int _p2Pick = 2;
        private int _arenaIndex = 0; // 0=Rooftop Senja, 1=Surabaya Neon, 2=Gerbang Bali, 3=Lapangan Sekolah
        private int _modeIndex = 0;  // 0=VsCPU, 1=Local2P, 2=SyncTest, 3=GGPO Online
        private int _cpuDiffIndex = 1; // Normal
        private int _ggpoSlot = 0;
        private string _localPortInput = "7000";
        private string _remoteIpInput = "127.0.0.1";
        private string _remotePortInput = "7001";

        private SpriteRenderer _stageBgSr;
        private Transform _hitSpark;
        private SpriteRenderer _hitSparkSr;
        private Transform[] _patriotHitOrbs;
        private SpriteRenderer[] _patriotHitOrbSrs;
        private float _p1TrailRatio = 1f;
        private float _p2TrailRatio = 1f;
        private float _p1GuardRatio = 1f;
        private float _p2GuardRatio = 1f;

        // Match Result Overlay ("... MENANG" matching reference step_43)
        private bool _showingMatchResult;
        private int _resultSelectedIndex;
        private int _resultWinner = -1;
        private int _resultP1Wins;
        private int _resultP2Wins;
        private int _resultP1Char;
        private int _resultP2Char;

        private static readonly string[] ResultMenuLabels =
        {
            "TANDING ULANG",
            "PILIH PETARUNG",
            "PILIH ARENA",
            "LAYAR UTAMA"
        };

        private readonly CharacterSelectUI _charSelectUI = new CharacterSelectUI();
        private readonly PauseMenuUI _pauseMenuUI = new PauseMenuUI();

        // Story Mode state & UI screens
        private bool _isStoryMode;
        private readonly StoryRunState _storyRun = new StoryRunState();
        private readonly StoryHeroSelectUI _storyHeroSelectUI = new StoryHeroSelectUI();
        private readonly StoryMapUI _storyMapUI = new StoryMapUI();
        private readonly StoryDialogueUI _storyDialogueUI = new StoryDialogueUI();
        private readonly StoryEndingUI _storyEndingUI = new StoryEndingUI();
        private bool InStoryNonFightScreen => _isStoryMode && _storyRun.Phase != StoryFlowPhase.Fighting;

        private AudioSource _combatAudio;
        private AudioClip _hit, _heavy, _block, _swing, _super, _ko;
        private FightGameState _lastAudioState;
        private int _webHitCounter;
        private int _lastWebP1Hp = -1;
        private int _lastWebP2Hp = -1;
        private Vector2 _lastResultMousePos = new Vector2(-999f, -999f);

        private void PlayCombatSounds(in FightGameState state)
        {
            var prev = _lastAudioState;
            _lastAudioState = state;
            if (InCharacterSelect || InStoryNonFightScreen || IsPaused || state.FrameNumber <= prev.FrameNumber) return;

            if (state.SuperFlashFrames > prev.SuperFlashFrames)
                _combatAudio.PlayOneShot(_super, .48f);

            if (StartedSwing(state.P1, prev.P1) || StartedSwing(state.P2, prev.P2))
                _combatAudio.PlayOneShot(_swing, .25f);

            if (state.HitSparkFrames > prev.HitSparkFrames)
            {
                bool heavy = state.HitSparkBlocked == 2 ||
                    state.P1.Health < prev.P1.Health && IsHeavy(prev.P2.Action) ||
                    state.P2.Health < prev.P2.Health && IsHeavy(prev.P1.Action);
                if (state.HitSparkBlocked == 3)
                    _combatAudio.PlayOneShot(_heavy, .23f);
                else
                    _combatAudio.PlayOneShot(state.HitSparkBlocked == 1 ? _block : heavy ? _heavy : _hit, .53f);
            }
            if (state.RoundOverFrames > prev.RoundOverFrames &&
                (state.P1.Health <= 0 || state.P2.Health <= 0))
                _combatAudio.PlayOneShot(_ko, .46f);
        }

        private static bool IsHeavy(FighterAction action) =>
            action == FighterAction.AttackHeavy || action == FighterAction.AttackUppercut;

        private static bool StartedSwing(in FighterState now, in FighterState before) =>
            (now.Action != before.Action || now.ActionFrame < before.ActionFrame) &&
            (IsHeavy(now.Action) || now.Action == FighterAction.AttackLight ||
             now.Action == FighterAction.AttackLowKick || now.Action == FighterAction.AttackSpecial);

        private void Awake()
        {
            _combatAudio = gameObject.AddComponent<AudioSource>();
            _combatAudio.playOnAwake = false;
            _hit = Resources.Load<AudioClip>("CombatSFX/Hit");
            _heavy = Resources.Load<AudioClip>("CombatSFX/Heavy");
            _block = Resources.Load<AudioClip>("CombatSFX/Block");
            _swing = Resources.Load<AudioClip>("CombatSFX/Swing");
            _super = Resources.Load<AudioClip>("CombatSFX/Super");
            _ko = Resources.Load<AudioClip>("CombatSFX/KO");
            if (Runner == null) Runner = GetComponent<FightGGPORunner>();
            if (MainCam == null) MainCam = Camera.main;

            if (MatchLaunchConfig.HasPendingSelection)
            {
                _isStoryMode = MatchLaunchConfig.IsStoryMode;
                Runner.Mode = MatchLaunchConfig.SelectedMode;
                Runner.CpuDifficulty = MatchLaunchConfig.SelectedDifficulty;
                Runner.AutoStartOnPlay = false;
                InCharacterSelect = !_isStoryMode;
                MatchLaunchConfig.HasPendingSelection = false;
                MatchLaunchConfig.IsStoryMode = false;
                if (_isStoryMode)
                {
                    _storyRun.ResetToHeroSelect();
                    _storyHeroSelectUI.Reset();
                }
            }

            _p1Pick = Runner.P1CharacterId;
            _p2Pick = Runner.P2CharacterId;
            _arenaIndex = Mathf.Clamp(MatchLaunchConfig.SelectedArenaIndex, 0, CharacterSelectUI.ArenaNames.Length - 1);
            _modeIndex = (int)Runner.Mode;
            _cpuDiffIndex = (int)Runner.CpuDifficulty;

            EnsureStageVisuals();
            ApplyArenaBackdrop(_arenaIndex);
            EnsureFighters();
            EnsureHitSpark();
            WebJoystickServer.EnsureInstance();
        }

        private void Start()
        {
            if (_isStoryMode && Runner != null)
            {
                InCharacterSelect = false;
                Runner.PreviewCharacters(_storyRun.SelectedHeroId, StoryRunState.KEPALA_SEKOLAH_ID);
            }
            else if (Runner != null && Runner.AutoStartOnPlay)
            {
                InCharacterSelect = false;
            }
            else if (Runner != null)
            {
                InCharacterSelect = true;
                _charSelectUI.ResetToCharacterSelect();
                Runner.PreviewCharacters(_p1Pick, _p2Pick);
            }
        }

        private void EnsureStageVisuals()
        {
            var existing = GameObject.Find("StageArena");
            if (existing != null)
            {
                Transform existingBg = existing.transform.Find("SchoolCourtyardBackdrop")
                                    ?? existing.transform.Find("ArenaBackdrop");
                _stageBgSr = existingBg != null ? existingBg.GetComponent<SpriteRenderer>() : null;
                Destruction = existing.GetComponent<StageDestructionController>();
                if (Destruction == null) Destruction = existing.AddComponent<StageDestructionController>();
                Destruction.Initialize(existingBg, _stageBgSr);
                return;
            }

            var arena = new GameObject("StageArena");
            var bgGo = new GameObject("ArenaBackdrop");
            bgGo.transform.SetParent(arena.transform, false);
            bgGo.transform.localPosition = new Vector3(0f, BG_WORLD_Y, 4f);
            _stageBgSr = bgGo.AddComponent<SpriteRenderer>();
            _stageBgSr.sortingOrder = -20;

            Destruction = arena.AddComponent<StageDestructionController>();
            Destruction.Initialize(bgGo.transform, _stageBgSr);
        }

        public void ApplyArenaBackdrop(int arenaIndex)
        {
            bool usePrincipalOffice = arenaIndex < 0;
            _arenaIndex = usePrincipalOffice ? -1 : Mathf.Clamp(arenaIndex, 0, CharacterSelectUI.ArenaResourcePaths.Length - 1);
            if (!usePrincipalOffice) MatchLaunchConfig.SelectedArenaIndex = _arenaIndex;
            if (_stageBgSr == null) return;

            string resPath = usePrincipalOffice
                ? "Story/Story_Stage_PrincipalOffice"
                : CharacterSelectUI.ArenaResourcePaths[_arenaIndex];
            Sprite bgSprite = Resources.Load<Sprite>(resPath);
            if (bgSprite == null)
            {
                Texture2D tex = Resources.Load<Texture2D>(resPath);
                if (tex != null)
                {
                    bgSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }

            if (bgSprite == null)
            {
                bgSprite = Resources.Load<Sprite>("Stage/SchoolCourtyard_BG");
            }

            if (bgSprite != null)
            {
                _stageBgSr.sprite = bgSprite;
                float spriteW = Mathf.Max(0.01f, bgSprite.bounds.size.x);
                float spriteH = Mathf.Max(0.01f, bgSprite.bounds.size.y);
                _stageBgSr.transform.localPosition = new Vector3(0f, BG_WORLD_Y, 4f);
                _stageBgSr.transform.localScale = new Vector3(BG_WORLD_W / spriteW, BG_WORLD_H / spriteH, 1f);
                _stageBgSr.color = Color.white;
            }
        }

        private void EnsureFighters()
        {
            if (P1View == null)
            {
                var go = new GameObject("Player1_View");
                P1View = go.AddComponent<FighterView>();
                P1View.EnsureVisuals();
            }

            if (P2View == null)
            {
                var go = new GameObject("Player2_View");
                P2View = go.AddComponent<FighterView>();
                P2View.EnsureVisuals();
            }
        }

        private void EnsureHitSpark()
        {
            if (_hitSpark != null) return;
            var go = new GameObject("HitSparkFX");
            _hitSpark = go.transform;
            _hitSparkSr = go.AddComponent<SpriteRenderer>();
            _hitSparkSr.sprite = FighterView.GetStarburstSprite();
            _hitSparkSr.sortingOrder = 25;
            go.SetActive(false);

            // Patriot yellow light orb hit spark burst (10 radial glowing yellow orbs)
            _patriotHitOrbs = new Transform[10];
            _patriotHitOrbSrs = new SpriteRenderer[10];
            for (int i = 0; i < _patriotHitOrbs.Length; i++)
            {
                var orbGo = new GameObject($"PatriotHitOrb_{i}");
                _patriotHitOrbs[i] = orbGo.transform;
                var sr = orbGo.AddComponent<SpriteRenderer>();
                sr.sprite = FighterView.GetSolarMoteSprite();
                sr.sortingOrder = 26;
                _patriotHitOrbSrs[i] = sr;
                orbGo.SetActive(false);
            }
        }

        public void PauseGame(int defaultSelection = 0)
        {
            if (InCharacterSelect || InStoryNonFightScreen || _showingMatchResult) return;
            IsPaused = true;
            if (Runner != null) Runner.IsPaused = true;
            _pauseMenuUI.Open(defaultSelection);
        }

        public void ResumeGame()
        {
            IsPaused = false;
            if (Runner != null && !_showingMatchResult) Runner.IsPaused = false;
        }

        public void LaunchMatchFromSelect()
        {
            _showingMatchResult = false;
            IsPaused = false;
            if (Runner != null) Runner.IsPaused = false;
            InCharacterSelect = false;
            _p1TrailRatio = 1f;
            _p2TrailRatio = 1f;
            _p1GuardRatio = 1f;
            _p2GuardRatio = 1f;
            ApplyArenaBackdrop(_arenaIndex);
            if (Destruction != null) Destruction.ResetDestruction();
            Runner.P1CharacterId = _p1Pick;
            Runner.P2CharacterId = _p2Pick;
            Runner.CpuDifficulty = (AIDifficulty)_cpuDiffIndex;

            if (_modeIndex == 0)
            {
                Runner.StartVsCPU(_p1Pick, _p2Pick, (AIDifficulty)_cpuDiffIndex);
            }
            else if (_modeIndex == 1)
            {
                Runner.StartLocal2P(_p1Pick, _p2Pick);
            }
            else if (_modeIndex == 2)
            {
                Runner.StartRollbackSyncTest(_p1Pick, _p2Pick, true);
            }
            else
            {
                ushort lp = ushort.TryParse(_localPortInput, out ushort p1) ? p1 : (ushort)7000;
                ushort rp = ushort.TryParse(_remotePortInput, out ushort p2) ? p2 : (ushort)7001;
                Runner.StartGGPOOnline(_p1Pick, _p2Pick, _ggpoSlot, lp, _remoteIpInput.Trim(), rp);
            }
        }

        public void OpenCharacterSelect()
        {
            _showingMatchResult = false;
            IsPaused = false;
            if (Runner != null) Runner.IsPaused = false;
            Runner.StopSession();
            InCharacterSelect = true;
            _charSelectUI.ResetToCharacterSelect();
            if (Destruction != null) Destruction.ResetDestruction();
            Runner.PreviewCharacters(_p1Pick, _p2Pick);
        }

        public void OpenArenaSelect()
        {
            _showingMatchResult = false;
            IsPaused = false;
            if (Runner != null) Runner.IsPaused = false;
            Runner.StopSession();
            InCharacterSelect = true;
            _charSelectUI.OpenArenaSelectDirectly();
            if (Destruction != null) Destruction.ResetDestruction();
            Runner.PreviewCharacters(_p1Pick, _p2Pick);
        }

        public void ReturnToMainMenu()
        {
            _showingMatchResult = false;
            IsPaused = false;
            FightInputReader.VirtualP1Input = 0;
            if (Runner != null)
            {
                Runner.IsPaused = false;
                Runner.StopSession();
            }
            SceneManager.LoadScene("MainMenuScene");
        }

        private void OnDestroy()
        {
            FightInputReader.VirtualP1Input = 0;
            if (Runner != null) Runner.IsPaused = false;
        }

        private void Update()
        {
            if (InStoryNonFightScreen)
            {
                UpdateStoryNonFightInput();
                return;
            }

            if (InCharacterSelect)
            {
                int prevP1 = _p1Pick;
                int prevP2 = _p2Pick;
                bool startFight = _charSelectUI.UpdateInput(
                    _modeIndex,
                    ref _p1Pick,
                    ref _p2Pick,
                    ref _arenaIndex,
                    out bool backToMenu);

                if (Runner != null && (_p1Pick != prevP1 || _p2Pick != prevP2))
                {
                    Runner.PreviewCharacters(_p1Pick, _p2Pick);
                }

                if (backToMenu)
                {
                    ReturnToMainMenu();
                    return;
                }

                if (startFight)
                {
                    LaunchMatchFromSelect();
                }
                return;
            }

            if (_showingMatchResult)
            {
                WebMenuInput.SampleOncePerFrame();
                MenuPlayerPulse web = WebMenuInput.Any;
                FightInputReader.ConsumeWebPauseToggle();
                if (web.Up)
                {
                    _resultSelectedIndex = (_resultSelectedIndex - 1 + ResultMenuLabels.Length) % ResultMenuLabels.Length;
                }
                else if (web.Down)
                {
                    _resultSelectedIndex = (_resultSelectedIndex + 1) % ResultMenuLabels.Length;
                }
                else if (web.Confirm)
                {
                    ExecuteResultAction(_resultSelectedIndex);
                }
                return;
            }

            if (IsPaused)
            {
                if (FightInputReader.ConsumeWebPauseToggle())
                {
                    if (_pauseMenuUI.CurrentPage == PauseSubPage.WebJoystick)
                    {
                        _pauseMenuUI.SetPage(PauseSubPage.Main);
                    }
                    else
                    {
                        ResumeGame();
                    }
                    return;
                }

                bool destEnabled = Destruction == null || Destruction.EffectsEnabled;
                PauseMenuAction webPauseAction = _pauseMenuUI.UpdateWebInput(ref _cpuDiffIndex, ref ShowHitboxes, ref destEnabled);
                if (Runner != null) Runner.CpuDifficulty = (AIDifficulty)_cpuDiffIndex;
                if (Destruction != null) Destruction.EffectsEnabled = destEnabled;
                if (webPauseAction != PauseMenuAction.None)
                {
                    ExecutePauseAction(webPauseAction);
                }
                return;
            }

            // Actively in match: keep menu input edge tracker fresh
            WebMenuInput.SampleOncePerFrame();

            if (FightInputReader.ConsumeWebPauseToggle() || Input.GetKeyDown(KeyCode.Escape))
            {
                PauseGame(0);
            }
        }

        private void ExecutePauseAction(PauseMenuAction pauseAction)
        {
            if (pauseAction == PauseMenuAction.Resume)
            {
                ResumeGame();
            }
            else if (pauseAction == PauseMenuAction.RestartMatch)
            {
                if (_isStoryMode)
                {
                    LaunchCurrentStoryStageFight();
                }
                else
                {
                    ResumeGame();
                    if (Destruction != null) Destruction.ResetDestruction();
                    Runner.ResetMatch();
                }
            }
            else if (pauseAction == PauseMenuAction.CharacterSelect)
            {
                if (_isStoryMode)
                {
                    IsPaused = false;
                    if (Runner != null) { Runner.IsPaused = false; Runner.StopSession(); }
                    _storyRun.ResetToHeroSelect();
                    _storyHeroSelectUI.Reset();
                }
                else
                {
                    OpenCharacterSelect();
                }
            }
            else if (pauseAction == PauseMenuAction.ArenaSelect)
            {
                if (_isStoryMode)
                {
                    IsPaused = false;
                    if (Runner != null) { Runner.IsPaused = false; Runner.StopSession(); }
                    _storyRun.Phase = StoryFlowPhase.StageMap;
                }
                else
                {
                    OpenArenaSelect();
                }
            }
            else if (pauseAction == PauseMenuAction.ReturnToMainMenu)
            {
                ReturnToMainMenu();
            }
        }

        private void LateUpdate()
        {
            if (Runner == null) return;

            var s = Runner.State;
            PlayCombatSounds(in s);
            PublishWebJoystickHud(in s);
            P1View.ApplyState(in s.P1, ShowHitboxes);
            P2View.ApplyState(in s.P2, ShowHitboxes);

            // Latch Match End Result Screen smoothly after K.O. tumble settles (matching step_43.png!)
            if (!InCharacterSelect && !InStoryNonFightScreen && !IsPaused && !_showingMatchResult &&
                s.MatchWinner >= 0 && s.RoundOverFrames > 0 && s.RoundOverFrames <= 62)
            {
                if (_isStoryMode && _storyRun.Phase == StoryFlowPhase.Fighting)
                {
                    HandleStoryMatchEnded(s.MatchWinner);
                }
                else
                {
                    _showingMatchResult = true;
                    _resultSelectedIndex = 0;
                    _resultWinner = s.MatchWinner;
                    _resultP1Wins = s.P1.RoundsWon;
                    _resultP2Wins = s.P2.RoundsWon;
                    _resultP1Char = s.P1.CharacterId;
                    _resultP2Char = s.P2.CharacterId;
                    if (Runner.Mode != FightSessionMode.GGPOOnline)
                    {
                        Runner.IsPaused = true;
                    }
                }
            }

            // Comic Hit / Block / Super / Ground Dust Burst
            bool showSpark = s.HitSparkFrames > 0;
            bool patriotLandedHit = showSpark && s.HitSparkBlocked != 1 && s.HitSparkBlocked != 3 &&
                ((s.P1.CharacterId == FightSimulation.PATRIOT_ID && s.P1.AttackHitConnected != 0) ||
                 (s.P2.CharacterId == FightSimulation.PATRIOT_ID && s.P2.AttackHitConnected != 0));
            bool patriotOnePunchImpact = patriotLandedHit && s.HitSparkBlocked == 2 &&
                ((s.P1.CharacterId == FightSimulation.PATRIOT_ID && s.P1.Action == FighterAction.AttackSuper) ||
                 (s.P2.CharacterId == FightSimulation.PATRIOT_ID && s.P2.Action == FighterAction.AttackSuper));
            bool mathBoardImpact = showSpark && s.HitSparkBlocked == 2 &&
                ((s.P1.CharacterId == FightSimulation.MATH_TEACHER_ID && s.P1.Action == FighterAction.AttackSuper) ||
                 (s.P2.CharacterId == FightSimulation.MATH_TEACHER_ID && s.P2.Action == FighterAction.AttackSuper));
            bool ambulanceImpact = showSpark && s.HitSparkBlocked == 2 &&
                ((s.P1.CharacterId == FightSimulation.FIRST_AID_ID && s.P1.Action == FighterAction.AttackSuper) ||
                 (s.P2.CharacterId == FightSimulation.FIRST_AID_ID && s.P2.Action == FighterAction.AttackSuper));

            _hitSpark.gameObject.SetActive(showSpark);
            if (_patriotHitOrbs != null)
            {
                for (int i = 0; i < _patriotHitOrbs.Length; i++)
                {
                    if (_patriotHitOrbs[i] != null) _patriotHitOrbs[i].gameObject.SetActive(false);
                }
            }

            if (showSpark)
            {
                float progress = 1f - (s.HitSparkFrames / 16f);
                Vector3 sparkPos = new Vector3(s.HitSparkX * INV_SCALE, s.HitSparkY * INV_SCALE, -0.1f);
                _hitSpark.position = sparkPos;
                if (s.HitSparkBlocked == 3)
                {
                    _hitSparkSr.sprite = FighterView.GetCircleSprite();
                    float dustW = 1.95f * (0.7f + progress * 0.8f);
                    float dustH = 0.56f * (0.8f + progress * 0.4f);
                    _hitSpark.localScale = new Vector3(dustW, dustH, 1f);
                    _hitSpark.localRotation = Quaternion.identity;
                    _hitSparkSr.color = new Color(0.86f, 0.82f, 0.74f, Mathf.Clamp01(s.HitSparkFrames / 12f) * 0.78f);
                }
                else if (s.HitSparkBlocked == 1)
                {
                    // Cyan comic guard shockwave ring
                    _hitSparkSr.sprite = FighterView.GetCircleSprite();
                    float sz = 1.25f * (0.65f + progress * 0.85f);
                    _hitSpark.localScale = new Vector3(sz, sz, 1f);
                    _hitSpark.localRotation = Quaternion.identity;
                    _hitSparkSr.color = new Color(0.28f, 0.88f, 1f, Mathf.Clamp01(s.HitSparkFrames / 12f) * 0.9f);
                }
                else if (patriotLandedHit)
                {
                    // Patriot golden solar hit spark / ONE PUNCH burst + 10 radial star motes!
                    float fade = Mathf.Clamp01(s.HitSparkFrames / 14f);
                    _hitSparkSr.sprite = patriotOnePunchImpact
                        ? FighterView.GetPatriotOnePunchBurstSprite()
                        : FighterView.GetPatriotHitSparkSprite();
                    float coreSize = patriotOnePunchImpact
                        ? Mathf.Lerp(1.6f, 5.2f, progress)
                        : Mathf.Lerp(1.1f, 2.25f, progress);
                    _hitSpark.localScale = new Vector3(coreSize, coreSize, 1f);
                    _hitSpark.localRotation = Quaternion.Euler(0f, 0f, progress * 120f);
                    _hitSparkSr.color = new Color(1f, 1f, 1f, fade * 0.98f);

                    if (_patriotHitOrbs != null)
                    {
                        float maxDist = patriotOnePunchImpact ? 2.65f : 1.35f;
                        for (int i = 0; i < _patriotHitOrbs.Length; i++)
                        {
                            float ang = (i / (float)_patriotHitOrbs.Length) * Mathf.PI * 2f + (s.FrameNumber * 0.09f);
                            float dist = Mathf.Lerp(0.18f, maxDist, Mathf.Sqrt(progress)) * (0.82f + (i % 3) * 0.14f);
                            float orbSz = (patriotOnePunchImpact ? 0.58f : 0.34f) * (1.15f - progress * 0.72f);
                            _patriotHitOrbs[i].gameObject.SetActive(true);
                            _patriotHitOrbs[i].position = sparkPos + new Vector3(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, -0.02f);
                            _patriotHitOrbs[i].localRotation = Quaternion.Euler(0f, 0f, ang * Mathf.Rad2Deg);
                            _patriotHitOrbs[i].localScale = new Vector3(orbSz, orbSz, 1f);
                            _patriotHitOrbSrs[i].color = new Color(1f, 0.94f, 0.42f, fade);
                        }
                    }
                }
                else
                {
                    Sprite[] vfxFrames = FighterSpriteLibrary.GetHitVfxFrames();
                    if (vfxFrames != null && vfxFrames.Length > 0 && s.HitSparkBlocked == 2)
                    {
                        int vIdx = Mathf.Clamp(Mathf.FloorToInt(progress * vfxFrames.Length), 0, vfxFrames.Length - 1);
                        _hitSparkSr.sprite = vfxFrames[vIdx];
                        _hitSpark.localScale = new Vector3(2.1f, 2.1f, 1f);
                        _hitSpark.localRotation = Quaternion.identity;
                        _hitSparkSr.color = Color.white;
                    }
                    else
                    {
                        // Spiky comic starburst flash!
                        _hitSparkSr.sprite = FighterView.GetStarburstSprite();
                        float baseSize = s.HitSparkBlocked == 2 ? 2.65f : 1.48f;
                        float size = baseSize * (0.65f + progress * 0.75f);
                        _hitSpark.localScale = new Vector3(size, size, 1f);
                        _hitSpark.localRotation = Quaternion.Euler(0f, 0f, s.FrameNumber * 17f);
                        Color sparkCol = s.HitSparkBlocked == 2
                            ? new Color(1f, 0.90f, 0.16f, 0.98f)
                            : new Color(1f, 0.56f, 0.10f, 0.95f);
                        _hitSparkSr.color = sparkCol;
                    }
                }
            }

            // Smooth HP damage trail & 5-segment guard meter animation
            if (!IsPaused && !_showingMatchResult)
            {
                float p1Target = Mathf.Clamp01(s.P1.Health / (float)Mathf.Max(1, s.P1.MaxHealth));
                float p2Target = Mathf.Clamp01(s.P2.Health / (float)Mathf.Max(1, s.P2.MaxHealth));
                _p1TrailRatio = p1Target > _p1TrailRatio ? p1Target : Mathf.MoveTowards(_p1TrailRatio, p1Target, Time.deltaTime * 0.55f);
                _p2TrailRatio = p2Target > _p2TrailRatio ? p2Target : Mathf.MoveTowards(_p2TrailRatio, p2Target, Time.deltaTime * 0.55f);

                // Visual 5-segment stamina/guard feedback (drains slightly during blockstun, recovers smoothly)
                _p1GuardRatio = s.P1.Action == FighterAction.Blockstun
                    ? Mathf.MoveTowards(_p1GuardRatio, 0.4f, Time.deltaTime * 0.85f)
                    : Mathf.MoveTowards(_p1GuardRatio, 1f, Time.deltaTime * 0.42f);
                _p2GuardRatio = s.P2.Action == FighterAction.Blockstun
                    ? Mathf.MoveTowards(_p2GuardRatio, 0.4f, Time.deltaTime * 0.85f)
                    : Mathf.MoveTowards(_p2GuardRatio, 1f, Time.deltaTime * 0.42f);
            }

            if (Destruction != null && !InCharacterSelect && !InStoryNonFightScreen && !IsPaused && !_showingMatchResult)
            {
                Destruction.ObserveState(in s, Time.deltaTime);
            }

            // Dynamic fighting camera + hitstop & Ultimate shake
            if (MainCam != null && !IsPaused && !_showingMatchResult)
            {
                float p1x = s.P1.PosX * INV_SCALE;
                float p2x = s.P2.PosX * INV_SCALE;
                float midX = Mathf.Clamp((p1x + p2x) * 0.5f, -2.6f, 2.6f);
                float dist = Mathf.Abs(p2x - p1x);
                float targetSize = InCharacterSelect ? 4.3f : Mathf.Clamp(3.4f + dist * 0.19f, 3.8f, 4.75f);
                float targetCamY = Mathf.Lerp(2.15f, 2.40f, Mathf.Clamp01((targetSize - 3.8f) / 0.95f));

                // Math Teacher UJIAN AKHIR close-up camera zoom while writing a² + b² = c² on the Pythagoras chalkboard!
                if (!InCharacterSelect)
                {
                    ref readonly var mathProf = ref FighterRoster.Get(FightSimulation.MATH_TEACHER_ID);
                    bool p1Writing = s.P1.CharacterId == FightSimulation.MATH_TEACHER_ID &&
                                     s.P1.Action == FighterAction.AttackSuper &&
                                     s.P1.ActionFrame < mathProf.Super.Startup - 4;
                    bool p2Writing = s.P2.CharacterId == FightSimulation.MATH_TEACHER_ID &&
                                     s.P2.Action == FighterAction.AttackSuper &&
                                     s.P2.ActionFrame < mathProf.Super.Startup - 4;
                    if (p1Writing || p2Writing)
                    {
                        FighterState writer = p1Writing ? s.P1 : s.P2;
                        float writerX = writer.PosX * INV_SCALE + (writer.Facing >= 0 ? 0.95f : -0.95f);
                        midX = Mathf.Clamp(writerX, -4.6f, 4.6f);
                        targetSize = 2.85f;
                        targetCamY = 1.75f;
                    }
                }

                bool shakeActive = s.HitstopFrames > 0 || (s.HitSparkBlocked == 3 && s.HitSparkFrames > 5);
                float shakeAmp = (patriotOnePunchImpact || mathBoardImpact || ambulanceImpact) ? 0.19f : 0.08f;
                float shakeX = shakeActive ? Mathf.Sin(Time.time * 90f) * shakeAmp : 0f;
                float shakeY = shakeActive ? Mathf.Cos(Time.time * 80f) * (shakeAmp * 0.75f) : 0f;

                if (Destruction != null && !InCharacterSelect)
                {
                    Vector2 destShake = Destruction.GetCameraShakeOffset();
                    shakeX += destShake.x;
                    shakeY += destShake.y;
                }

                MainCam.orthographic = true;
                MainCam.orthographicSize = Mathf.Lerp(MainCam.orthographicSize, targetSize, Time.deltaTime * 10f);
                MainCam.transform.position = Vector3.Lerp(
                    MainCam.transform.position,
                    new Vector3(midX + shakeX, targetCamY + shakeY, -10f),
                    Time.deltaTime * 14f);
            }
        }

        private void OnGUI()
        {
            if (Runner == null) return;
            ArcadeStyleUI.EnsureInit();

            if (InStoryNonFightScreen)
            {
                FightInputReader.VirtualP1Input = 0;
                DrawStoryOverlay();
                return;
            }

            if (InCharacterSelect)
            {
                FightInputReader.VirtualP1Input = 0;
                DrawCharacterSelectOverlay();
                return;
            }

            DrawMatchHUD();

            if (_showingMatchResult)
            {
                FightInputReader.VirtualP1Input = 0;
                DrawMatchResultOverlay();
                return;
            }

            if (IsPaused)
            {
                FightInputReader.VirtualP1Input = 0;
                bool destEnabled = Destruction == null || Destruction.EffectsEnabled;
                PauseMenuAction pauseAction = _pauseMenuUI.Draw(
                    Runner.State,
                    Runner.Mode,
                    ref _cpuDiffIndex,
                    ref ShowHitboxes,
                    ref destEnabled);

                Runner.CpuDifficulty = (AIDifficulty)_cpuDiffIndex;
                if (Destruction != null) Destruction.EffectsEnabled = destEnabled;

                if (pauseAction != PauseMenuAction.None)
                {
                    ExecutePauseAction(pauseAction);
                }
            }
        }

        private void DrawCharacterSelectOverlay()
        {
            int prevArena = _arenaIndex;
            bool fightNow = _charSelectUI.Draw(
                ref _modeIndex,
                ref _cpuDiffIndex,
                ref _p1Pick,
                ref _p2Pick,
                ref _arenaIndex,
                ref _ggpoSlot,
                ref _localPortInput,
                ref _remoteIpInput,
                ref _remotePortInput,
                out bool backToMenu);

            if (_arenaIndex != prevArena)
            {
                ApplyArenaBackdrop(_arenaIndex);
            }

            Runner.PreviewCharacters(_p1Pick, _p2Pick);

            if (backToMenu)
            {
                ReturnToMainMenu();
            }
            else if (fightNow)
            {
                LaunchMatchFromSelect();
            }
        }

        private void DrawMatchHUD()
        {
            var s = Runner.State;
            ref readonly var p1Prof = ref FighterRoster.Get(s.P1.CharacterId);
            ref readonly var p2Prof = ref FighterRoster.Get(s.P2.CharacterId);

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            // 1. Ultimate Cutscene Overlay (Letterbox + Rotating Comic Speedlines + Portrait Cut-in!)
            if (s.SuperFlashFrames > 0)
            {
                DrawUltimateCutsceneOverlay(w, h, scale, in s, in p1Prof, in p2Prof);
            }

            // 2. Top Arcade HUD: P1 Skewed HP Bar | Circular Ring Timer | P2 Skewed HP Bar | Chamfered Pause II
            float timerSize = Mathf.Clamp(82f * scale, 56f, 102f);
            float pauseSz = Mathf.Clamp(44f * scale, 32f, 54f);
            float sideMargin = Mathf.Clamp(22f * scale, 12f, 34f);
            float topBarY = Mathf.Clamp(36f * scale, 24f, 48f);
            float barH = Mathf.Clamp(24f * scale, 16f, 30f);

            float timerX = (w - timerSize) * 0.5f;
            float barGapFromTimer = 26f * scale;
            float p1BarX = sideMargin;
            float p1BarW = Mathf.Max(160f, timerX - barGapFromTimer - p1BarX);
            float p2BarX = timerX + timerSize + barGapFromTimer;
            float p2BarW = Mathf.Max(160f, (w - pauseSz - sideMargin - 16f * scale) - p2BarX);

            float p1Ratio = Mathf.Clamp01(s.P1.Health / (float)Mathf.Max(1, s.P1.MaxHealth));
            float p2Ratio = Mathf.Clamp01(s.P2.Health / (float)Mathf.Max(1, s.P2.MaxHealth));
            int p1HpDisplay = s.P1.Health <= 0 ? 0 : Mathf.Max(1, Mathf.CeilToInt(p1Ratio * 100f));
            int p2HpDisplay = s.P2.Health <= 0 ? 0 : Mathf.Max(1, Mathf.CeilToInt(p2Ratio * 100f));

            float p1UltRatio = Mathf.Clamp01(s.P1.SuperMeter / (float)FightGameState.MAX_SUPER_METER);
            float p2UltRatio = Mathf.Clamp01(s.P2.SuperMeter / (float)FightGameState.MAX_SUPER_METER);
            bool p1UltReady = s.P1.SuperMeter >= FightGameState.MAX_SUPER_METER;
            bool p2UltReady = s.P2.SuperMeter >= FightGameState.MAX_SUPER_METER;

            string p2Tag = (_isStoryMode && _storyRun.CurrentStage.IsFinalBoss)
                ? "BOSS"
                : (Runner.Mode == FightSessionMode.VsCPU || Runner.Mode == FightSessionMode.RollbackSyncTest) ? "CPU" : "P2";

            ArcadeStyleUI.DrawFighterHUD(
                isP1: true,
                barX: p1BarX,
                barY: topBarY,
                barW: p1BarW,
                barH: barH,
                fighterName: p1Prof.Name,
                roleTag: "P1",
                hpDisplayValue: p1HpDisplay,
                hpRatio: p1Ratio,
                trailRatio: _p1TrailRatio,
                staminaRatio: _p1GuardRatio,
                isBlocking: s.P1.Action == FighterAction.Blockstun || s.P1.Action == FighterAction.DivineGuard,
                roundsWon: s.P1.RoundsWon,
                ultRatio: p1UltRatio,
                ultReady: p1UltReady,
                scale: scale);

            ArcadeStyleUI.DrawFighterHUD(
                isP1: false,
                barX: p2BarX,
                barY: topBarY,
                barW: p2BarW,
                barH: barH,
                fighterName: p2Prof.Name,
                roleTag: p2Tag,
                hpDisplayValue: p2HpDisplay,
                hpRatio: p2Ratio,
                trailRatio: _p2TrailRatio,
                staminaRatio: _p2GuardRatio,
                isBlocking: s.P2.Action == FighterAction.Blockstun || s.P2.Action == FighterAction.DivineGuard,
                roundsWon: s.P2.RoundsWon,
                ultRatio: p2UltRatio,
                ultReady: p2UltReady,
                scale: scale);

            // Circular Glowing Ring Timer
            int seconds = Mathf.CeilToInt(s.RoundTimerFrames / 60f);
            ArcadeStyleUI.DrawCircularTimer(new Rect(timerX, 10f * scale, timerSize, timerSize), seconds.ToString("00"), scale);

            if (_isStoryMode)
            {
                ref readonly var st = ref _storyRun.CurrentStage;
                float stW = Mathf.Clamp(280f * scale, 190f, 350f);
                float stH = Mathf.Clamp(24f * scale, 18f, 30f);
                string badgeText = st.IsFinalBoss
                    ? "FINAL BOSS · RUANG KEPALA SEKOLAH"
                    : $"STORY STAGE {st.StageNumber}/5 · {st.LocationName}";
                ArcadeStyleUI.DrawModeRibbon(
                    new Rect((w - stW) * 0.5f, 10f * scale + timerSize + 4f * scale, stW, stH),
                    badgeText,
                    scale,
                    0f,
                    st.IsFinalBoss ? ArcadeStyleUI.HpRed : ArcadeStyleUI.HotYellow);
            }

            // Top-Right Chamfered Pause Button (II)
            if (!IsPaused && !_showingMatchResult)
            {
                if (ArcadeStyleUI.DrawChamferPauseButton(new Rect(w - pauseSz - 16f * scale, 12f * scale, pauseSz, pauseSz), isPaused: false))
                {
                    PauseGame(0);
                }
            }

            // 3. Combo Counters (Dark arcade HIT box accented with MisBits Cyan/Red starburst notification badges!)
            if (s.P1.ComboDisplayTimer > 0 && s.P1.LastComboDealt >= 2)
            {
                DrawComboBadge(new Rect(sideMargin + 44f * scale, topBarY + barH + 46f * scale, 165f * scale, 34f * scale),
                    $"HIT  {s.P1.LastComboDealt}!", ArcadeStyleUI.P1Cyan, ArcadeStyleUI.IconComboBurstP1, isP1: true, scale: scale);
            }
            if (s.P2.ComboDisplayTimer > 0 && s.P2.LastComboDealt >= 2)
            {
                DrawComboBadge(new Rect(w - sideMargin - 218f * scale, topBarY + barH + 46f * scale, 165f * scale, 34f * scale),
                    $"HIT  {s.P2.LastComboDealt}!", ArcadeStyleUI.P2Orange, ArcadeStyleUI.IconComboBurstP2, isP1: false, scale: scale);
            }

            // 4. Giant Comic Round Start & K.O.! Callouts + MisBits Starburst Notification Badges!
            if (!_showingMatchResult && !IsPaused)
            {
                if (s.RoundOverFrames > 0)
                {
                    bool isKo = s.P1.Health <= 0 || s.P2.Health <= 0;
                    string koText = isKo ? "K.O.!" : "WAKTU HABIS!";
                    Texture2D calloutIcon = isKo ? ArcadeStyleUI.IconKOSkull : ArcadeStyleUI.IconStopwatch;
                    if (calloutIcon != null)
                    {
                        float iconSz = Mathf.Clamp(116f * scale, 68f, 148f);
                        float pulse = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 12f);
                        float sz = iconSz * pulse;
                        GUI.DrawTexture(new Rect((w - sz) * 0.5f, h * 0.34f - sz * 0.78f, sz, sz), calloutIcon, ScaleMode.ScaleToFit);
                    }
                    ArcadeStyleUI.DrawComicHeading(
                        new Rect(0, h * 0.34f, w, 130f * scale),
                        koText,
                        Mathf.Clamp(Mathf.RoundToInt(108f * scale), 56, 138),
                        -6f,
                        ArcadeStyleUI.ComicOrange,
                        strokePx: 6f * scale,
                        hotDropShadow: true);
                }
                else if (s.FrameNumber > 0 && s.FrameNumber < 78)
                {
                    bool isFight = s.FrameNumber >= 46;
                    string callout = !isFight ? $"RONDE {s.RoundNumber}" : "FIGHT!";
                    Color fillCol = !isFight ? ArcadeStyleUI.ComicOrange : ArcadeStyleUI.HotYellow;
                    if (isFight && ArcadeStyleUI.IconAlertBurst != null)
                    {
                        float iconSz = Mathf.Clamp(82f * scale, 48f, 104f);
                        float offset = 205f * scale;
                        GUI.DrawTexture(new Rect(w * 0.5f - offset - iconSz * 0.5f, h * 0.34f + 22f * scale, iconSz, iconSz), ArcadeStyleUI.IconAlertBurst, ScaleMode.ScaleToFit);
                        GUI.DrawTexture(new Rect(w * 0.5f + offset - iconSz * 0.5f, h * 0.34f + 22f * scale, iconSz, iconSz), ArcadeStyleUI.IconAlertBurst, ScaleMode.ScaleToFit);
                    }
                    ArcadeStyleUI.DrawComicHeading(
                        new Rect(0, h * 0.34f, w, 130f * scale),
                        callout,
                        Mathf.Clamp(Mathf.RoundToInt(106f * scale), 56, 136),
                        -6f,
                        fillCol,
                        strokePx: 6f * scale,
                        hotDropShadow: true);
                }
            }

            // 5. Bottom On-Screen Hexagonal Control Cluster + Orange-Trimmed Arcade Footer Bar
            DrawBottomHexControlsAndFooter(w, h, scale, in s, p1UltReady);
        }

        private void DrawComboBadge(Rect r, string text, Color accent, Texture2D burstIcon, bool isP1, float scale)
        {
            Matrix4x4 prev = GUI.matrix;
            ArcadeStyleUI.ApplyHorizontalSkew(r.center, -8f);
            ArcadeStyleUI.DrawRect(new Rect(r.x + 3f, r.y + 3f, r.width, r.height), new Color(0f, 0f, 0f, 0.72f));
            ArcadeStyleUI.DrawRect(r, ArcadeStyleUI.InkBlack);
            ArcadeStyleUI.DrawRect(new Rect(r.x, r.y, 5f * scale, r.height), accent);
            ArcadeStyleUI.DrawOutlinedText(r, text, Mathf.Clamp(Mathf.RoundToInt(22f * scale), 14, 28), ArcadeStyleUI.AccentYellow, true, TextAnchor.MiddleCenter, 1.6f, italic: true);
            GUI.matrix = prev;

            if (burstIcon != null)
            {
                float bSz = r.height * 1.48f;
                float bx = isP1 ? (r.x - bSz * 0.58f) : (r.xMax - bSz * 0.42f);
                Rect br = new Rect(bx, r.center.y - bSz * 0.52f, bSz, bSz);
                GUI.DrawTexture(br, burstIcon, ScaleMode.ScaleToFit);
            }
        }

        private void DrawUltimateCutsceneOverlay(float w, float h, float scale, in FightGameState s, in FighterProfile p1Prof, in FighterProfile p2Prof)
        {
            bool isP1 = s.SuperFlashOwner != 1;
            FighterProfile owner = isP1 ? p1Prof : p2Prof;

            // Deep dark indigo backdrop (#020412cc)
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.008f, 0.016f, 0.071f, 0.80f));

            // Rotating radial comic speedlines tinted in fighter's signature energy color!
            float diag = Mathf.Sqrt(w * w + h * h) * 1.15f;
            Rect speedRect = new Rect((w - diag) * 0.5f, (h - diag) * 0.5f, diag, diag);
            Matrix4x4 prevM = GUI.matrix;
            GUIUtility.RotateAroundPivot(Time.unscaledTime * 85f, new Vector2(w * 0.5f, h * 0.5f));
            Color prevC = GUI.color;
            GUI.color = new Color(owner.EnergyColor.r, owner.EnergyColor.g, owner.EnergyColor.b, 0.72f);
            GUI.DrawTexture(speedRect, ArcadeStyleUI.SpeedLinesTex, ScaleMode.StretchToFill);
            GUI.color = prevC;
            GUI.matrix = prevM;

            // Cinematic 10% black letterbox bars top & bottom (matching step_36.png!)
            float barH = h * 0.10f;
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, barH), Color.black);
            ArcadeStyleUI.DrawRect(new Rect(0, h - barH, w, barH), Color.black);

            // Dramatic zoomed-in fighter portrait cut-in card
            Texture2D port = FighterSpriteLibrary.GetPortrait(owner.Id);
            if (port != null)
            {
                float cardH = h * 0.52f;
                float cardW = cardH * 0.85f;
                float cx = isP1 ? w * 0.24f : w * 0.76f;
                Rect pr = new Rect(cx - cardW * 0.5f, h * 0.22f, cardW, cardH);
                GUI.DrawTexture(pr, port, ScaleMode.ScaleToFit);
            }

            // Bold comic ULTIMATE callout banner
            string ultTitle = owner.Id == FightSimulation.KUMIKO_ID
                ? $"{owner.Name}  —  GARUDA NUSANTARA!!"
                : !string.IsNullOrEmpty(owner.SuperName)
                ? $"{owner.Name}  —  {owner.SuperName}!!"
                : $"{owner.Name}  —  ULTIMATE!!";
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, h * 0.36f, w, 96f * scale),
                ultTitle,
                Mathf.Clamp(Mathf.RoundToInt(68f * scale), 36, 86),
                -5f,
                Color.Lerp(owner.EnergyColor, ArcadeStyleUI.HotYellow, 0.45f),
                strokePx: 5f * scale,
                hotDropShadow: true);
        }

        private void DrawBottomHexControlsAndFooter(float w, float h, float scale, in FightGameState s, bool p1UltReady)
        {
            float footerH = Mathf.Clamp(32f * scale, 24f, 40f);
            float hexSz = Mathf.Clamp(58f * scale, 34f, 80f);
            float padBottom = footerH + 14f * scale;

            // Track live virtual P1 hex button presses (only while active & unpaused)
            long virtualInput = 0;
            bool interactive = !IsPaused && !_showingMatchResult;

            // Bottom-Left Cluster: Left (A), Right (D), Jump (W)
            long webP1 = FightInputReader.WebP1Input;
            float lx = 26f * scale;
            float ly = h - padBottom - hexSz;
            bool pressA = Input.GetKey(KeyCode.A) || FightInputReader.Has(webP1, FightInputFlags.Left);
            bool pressD = Input.GetKey(KeyCode.D) || FightInputReader.Has(webP1, FightInputFlags.Right);
            bool pressW = Input.GetKey(KeyCode.W) || FightInputReader.Has(webP1, FightInputFlags.Up);

            if (ArcadeStyleUI.DrawHexActionButton(new Rect(lx, ly, hexSz, hexSz), "A", ArcadeStyleUI.HexMoveCyan, pressA, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Left;
            if (ArcadeStyleUI.DrawHexActionButton(new Rect(lx + hexSz * 1.16f, ly, hexSz, hexSz), "D", ArcadeStyleUI.HexMoveCyan, pressD, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Right;
            if (ArcadeStyleUI.DrawHexActionButton(new Rect(lx + hexSz * 2.24f, ly - hexSz * 0.46f, hexSz, hexSz), "W", ArcadeStyleUI.HexJumpGreen, pressW, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Up;

            // Bottom-Right Cluster: Special/Block (L), Light (J), Heavy (K), and elevated ULT (K+L)
            float rx = w - 26f * scale - hexSz;
            bool pressJ = Input.GetKey(KeyCode.J) || FightInputReader.Has(webP1, FightInputFlags.Light);
            bool pressK = Input.GetKey(KeyCode.K) || FightInputReader.Has(webP1, FightInputFlags.Heavy);
            bool pressL = Input.GetKey(KeyCode.L) || FightInputReader.Has(webP1, FightInputFlags.Special);
            bool pressUlt = pressK && pressL;

            if (ArcadeStyleUI.DrawHexActionButton(new Rect(rx, ly, hexSz, hexSz), "K", ArcadeStyleUI.HexHeavyGold, pressK, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Heavy;
            if (ArcadeStyleUI.DrawHexActionButton(new Rect(rx - hexSz * 1.16f, ly, hexSz, hexSz), "J", ArcadeStyleUI.HexLightPink, pressJ, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Light;
            if (ArcadeStyleUI.DrawHexActionButton(new Rect(rx - hexSz * 2.24f, ly - hexSz * 0.42f, hexSz, hexSz), "L", ArcadeStyleUI.HexBlockPurple, pressL, false, scale) && interactive)
                virtualInput |= (long)FightInputFlags.Special;

            Color ultHexCol = p1UltReady ? ArcadeStyleUI.HexUltReady : ArcadeStyleUI.HexUltIdle;
            if (ArcadeStyleUI.DrawHexActionButton(new Rect(rx - hexSz * 0.28f, ly - hexSz * 1.18f, hexSz * 1.06f, hexSz * 1.06f), "K+L", ultHexCol, pressUlt, p1UltReady, scale) && interactive)
            {
                virtualInput |= (long)(FightInputFlags.Heavy | FightInputFlags.Special);
            }

            if (Event.current.type == EventType.Repaint)
            {
                FightInputReader.VirtualP1Input = virtualInput;
            }

            // Sleek Dark Footer Strip (#080808e8 + 2px solid #ff6500 top border matching step_22.png!)
            Rect foot = new Rect(0f, h - footerH, w, footerH);
            ArcadeStyleUI.DrawRect(foot, new Color(0.031f, 0.031f, 0.035f, 0.92f));
            ArcadeStyleUI.DrawRect(new Rect(0f, foot.y, w, 2f), ArcadeStyleUI.Hex(0xFF6500));

            int footFs = Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 18);
            ArcadeStyleUI.DrawBodyText(
                new Rect(18f * scale, foot.y, w * 0.72f, footerH),
                "P1   A D  Gerak    W  Lompat    J  Light    K  Heavy    S+K  Sapu    L  Spesial    K+L  Ult",
                footFs,
                new Color(0.95f, 0.95f, 0.98f, 0.96f),
                TextAnchor.MiddleLeft);

            string arenaFooterName = (_arenaIndex < 0)
                ? "RUANG KEPALA SEKOLAH"
                : CharacterSelectUI.ArenaNames[Mathf.Clamp(_arenaIndex, 0, CharacterSelectUI.ArenaNames.Length - 1)];

            string rightInfo = Runner.Mode == FightSessionMode.GGPOOnline
                ? $"GGPO {Runner.LastPingMs}ms · RB {Runner.RollbackCount}   ·   ESC  Jeda"
                : Runner.Mode == FightSessionMode.RollbackSyncTest
                ? $"SyncTest OK ({Runner.SyncTestChecksPassed})   ·   ESC  Jeda"
                : $"{arenaFooterName}   ·   ESC  Jeda";

            ArcadeStyleUI.DrawBodyText(
                new Rect(w * 0.62f, foot.y, w * 0.38f - 18f * scale, footerH),
                rightInfo,
                footFs,
                new Color(0.92f, 0.92f, 0.96f, 0.92f),
                TextAnchor.MiddleRight);
        }

        private void DrawMatchResultOverlay()
        {
            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            // Keyboard navigation on Match Result screen
            Event ev = Event.current;
            if (ev != null && ev.type == EventType.KeyDown)
            {
                if (ev.keyCode == KeyCode.UpArrow || ev.keyCode == KeyCode.W)
                {
                    _resultSelectedIndex = (_resultSelectedIndex - 1 + ResultMenuLabels.Length) % ResultMenuLabels.Length;
                    ev.Use();
                }
                else if (ev.keyCode == KeyCode.DownArrow || ev.keyCode == KeyCode.S)
                {
                    _resultSelectedIndex = (_resultSelectedIndex + 1) % ResultMenuLabels.Length;
                    ev.Use();
                }
                else if (ev.keyCode == KeyCode.Return || ev.keyCode == KeyCode.KeypadEnter || ev.keyCode == KeyCode.Space)
                {
                    ev.Use();
                    ExecuteResultAction(_resultSelectedIndex);
                    return;
                }
            }

            // 1. Dim violet-black overlay (#09061bcc) keeping KO'd arena visible behind
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), ArcadeStyleUI.OverlayDim);

            ref readonly var p1Prof = ref FighterRoster.Get(_resultP1Char);
            ref readonly var p2Prof = ref FighterRoster.Get(_resultP2Char);
            string title = _resultWinner == 0 ? $"{p1Prof.Name} MENANG"
                         : _resultWinner == 1 ? $"{p2Prof.Name} MENANG"
                         : "SERI!";

            // 2. Giant Orange Comic Winner Heading + MisBits Golden Starburst Crown Emblem!
            float titleY = h * 0.21f;
            float titleH = Mathf.Clamp(88f * scale, 56f, 110f);
            if (_resultWinner >= 0 && ArcadeStyleUI.IconWinnerCrown != null)
            {
                float crownSz = Mathf.Clamp(98f * scale, 60f, 124f);
                float bob = Mathf.Sin(Time.unscaledTime * 4.5f) * 4f * scale;
                GUI.DrawTexture(new Rect((w - crownSz) * 0.5f, titleY - crownSz * 0.86f + bob, crownSz, crownSz), ArcadeStyleUI.IconWinnerCrown, ScaleMode.ScaleToFit);
            }
            ArcadeStyleUI.DrawComicHeading(
                new Rect(0, titleY, w, titleH),
                title,
                Mathf.Clamp(Mathf.RoundToInt(78f * scale), 42, 98),
                -3.5f,
                ArcadeStyleUI.ComicOrange,
                strokePx: 5.2f * scale,
                hotDropShadow: true);

            // 3. Dark Scoreboard Bar with 6px Orange Left Border ("RYUJIN   2  -  0   KUMIKO")
            float scoreW = Mathf.Clamp(440f * scale, 280f, 540f);
            float scoreH = Mathf.Clamp(54f * scale, 38f, 64f);
            Rect scoreRect = new Rect((w - scoreW) * 0.5f, titleY + titleH + 8f * scale, scoreW, scoreH);
            ArcadeStyleUI.DrawAccentCard(scoreRect, scale);
            ArcadeStyleUI.DrawBodyText(
                scoreRect,
                $"{p1Prof.Name}    {_resultP1Wins}   -   {_resultP2Wins}    {p2Prof.Name}",
                Mathf.Clamp(Mathf.RoundToInt(24f * scale), 15, 30),
                Color.white,
                TextAnchor.MiddleCenter);

            // 4. Stacked Comic Speech-Bubble Buttons (matching step_43.png!)
            float btnW = Mathf.Clamp(330f * scale, 220f, 400f);
            float btnH = Mathf.Clamp(58f * scale, 40f, 68f);
            float gap = Mathf.Clamp(12f * scale, 8f, 16f);
            float startY = scoreRect.yMax + 20f * scale;
            float startX = (w - btnW) * 0.5f;

            Vector2 mousePos = Event.current.mousePosition;
            bool mouseMoved = (mousePos - _lastResultMousePos).sqrMagnitude > 1.5f;
            if (mouseMoved && Event.current.type == EventType.Repaint)
            {
                _lastResultMousePos = mousePos;
            }

            for (int i = 0; i < ResultMenuLabels.Length; i++)
            {
                Rect row = new Rect(startX, startY + i * (btnH + gap), btnW, btnH);
                if (mouseMoved && row.Contains(mousePos) && Event.current.type == EventType.Repaint)
                {
                    _resultSelectedIndex = i;
                }

                if (ArcadeStyleUI.DrawSpeechBubbleButton(row, ResultMenuLabels[i], i == _resultSelectedIndex, scale))
                {
                    ExecuteResultAction(i);
                    return;
                }
            }
        }

        private void PublishWebJoystickHud(in FightGameState s)
        {
            var server = WebJoystickServer.Instance;
            if (server == null || server.ConnectedCount == 0) return;

            int hitTarget = -1;
            if (!InCharacterSelect && _lastWebP1Hp >= 0 && s.P1.Health < _lastWebP1Hp)
            {
                _webHitCounter++;
                hitTarget = 0;
            }
            else if (!InCharacterSelect && _lastWebP2Hp >= 0 && s.P2.Health < _lastWebP2Hp)
            {
                _webHitCounter++;
                hitTarget = 1;
            }
            _lastWebP1Hp = s.P1.Health;
            _lastWebP2Hp = s.P2.Health;

            ref readonly var p1Prof = ref FighterRoster.Get(s.P1.CharacterId);
            ref readonly var p2Prof = ref FighterRoster.Get(s.P2.CharacterId);

            bool isKo = !InCharacterSelect && s.RoundOverFrames > 0 && (s.P1.Health <= 0 || s.P2.Health <= 0);
            var snap = new WebHudSnapshot
            {
                InMatch = !InCharacterSelect && !_showingMatchResult,
                IsPaused = IsPaused,
                RoundNumber = s.RoundNumber,
                TimerSeconds = Mathf.CeilToInt(s.RoundTimerFrames / 60f),
                P1Name = p1Prof.Name,
                P1Hp = s.P1.Health,
                P1MaxHp = s.P1.MaxHealth > 0 ? s.P1.MaxHealth : p1Prof.MaxHealth,
                P1Ult = s.P1.SuperMeter,
                P1Wins = s.P1.RoundsWon,
                P2Name = p2Prof.Name,
                P2Hp = s.P2.Health,
                P2MaxHp = s.P2.MaxHealth > 0 ? s.P2.MaxHealth : p2Prof.MaxHealth,
                P2Ult = s.P2.SuperMeter,
                P2Wins = s.P2.RoundsWon,
                IsKo = isKo,
                HitEventId = _webHitCounter,
                HitTargetSlot = hitTarget
            };

            server.PublishHudState(in snap, forceImmediate: hitTarget >= 0 || isKo);
        }

        private void ExecuteResultAction(int index)
        {
            switch (index)
            {
                case 0: // TANDING ULANG
                    LaunchMatchFromSelect();
                    break;
                case 1: // PILIH PETARUNG
                    OpenCharacterSelect();
                    break;
                case 2: // PILIH ARENA
                    OpenArenaSelect();
                    break;
                case 3: // LAYAR UTAMA
                    ReturnToMainMenu();
                    break;
            }
        }

        // =========================================================================
        // STORY MODE FLOW CONTROLLER
        // =========================================================================

        private void UpdateStoryNonFightInput()
        {
            switch (_storyRun.Phase)
            {
                case StoryFlowPhase.HeroSelect:
                {
                    int prevHero = _storyRun.SelectedHeroId;
                    bool confirm = _storyHeroSelectUI.UpdateInput(ref _storyRun.SelectedHeroId, out bool backToMenu);
                    if (Runner != null && _storyRun.SelectedHeroId != prevHero)
                    {
                        Runner.PreviewCharacters(_storyRun.SelectedHeroId, StoryRunState.KEPALA_SEKOLAH_ID);
                    }
                    if (backToMenu)
                    {
                        ReturnToMainMenu();
                    }
                    else if (confirm)
                    {
                        BeginStoryRunWithHero(_storyRun.SelectedHeroId);
                    }
                    break;
                }
                case StoryFlowPhase.PrologueDialogue:
                {
                    if (_storyDialogueUI.UpdateInput(_storyRun))
                    {
                        _storyRun.Phase = StoryFlowPhase.StageMap;
                    }
                    break;
                }
                case StoryFlowPhase.StageMap:
                {
                    bool go = _storyMapUI.UpdateInput(out bool backToHero);
                    if (backToHero)
                    {
                        _storyRun.ResetToHeroSelect();
                        _storyHeroSelectUI.Reset();
                    }
                    else if (go)
                    {
                        BeginCurrentStoryStageDialogue();
                    }
                    break;
                }
                case StoryFlowPhase.PreFightDialogue:
                {
                    if (_storyDialogueUI.UpdateInput(_storyRun))
                    {
                        LaunchCurrentStoryStageFight();
                    }
                    break;
                }
                case StoryFlowPhase.PostFightDialogue:
                {
                    if (_storyDialogueUI.UpdateInput(_storyRun))
                    {
                        CompletePostFightDialogue();
                    }
                    break;
                }
            }
        }

        private void DrawStoryOverlay()
        {
            switch (_storyRun.Phase)
            {
                case StoryFlowPhase.HeroSelect:
                {
                    bool confirm = _storyHeroSelectUI.Draw(ref _storyRun.SelectedHeroId, out bool backToMenu);
                    if (backToMenu)
                    {
                        ReturnToMainMenu();
                    }
                    else if (confirm)
                    {
                        BeginStoryRunWithHero(_storyRun.SelectedHeroId);
                    }
                    break;
                }
                case StoryFlowPhase.PrologueDialogue:
                {
                    if (_storyDialogueUI.Draw(_storyRun))
                    {
                        _storyRun.Phase = StoryFlowPhase.StageMap;
                    }
                    break;
                }
                case StoryFlowPhase.StageMap:
                {
                    bool go = _storyMapUI.Draw(_storyRun, out bool backToHero);
                    if (backToHero)
                    {
                        _storyRun.ResetToHeroSelect();
                        _storyHeroSelectUI.Reset();
                    }
                    else if (go)
                    {
                        BeginCurrentStoryStageDialogue();
                    }
                    break;
                }
                case StoryFlowPhase.PreFightDialogue:
                {
                    if (_storyDialogueUI.Draw(_storyRun))
                    {
                        LaunchCurrentStoryStageFight();
                    }
                    break;
                }
                case StoryFlowPhase.PostFightDialogue:
                {
                    if (_storyDialogueUI.Draw(_storyRun))
                    {
                        CompletePostFightDialogue();
                    }
                    break;
                }
                case StoryFlowPhase.DefeatOverlay:
                {
                    StoryDefeatAction act = _storyEndingUI.DrawDefeatOverlay(_storyRun);
                    if (act == StoryDefeatAction.RetryStage)
                    {
                        LaunchCurrentStoryStageFight();
                    }
                    else if (act == StoryDefeatAction.ViewMap)
                    {
                        _storyRun.Phase = StoryFlowPhase.StageMap;
                    }
                    else if (act == StoryDefeatAction.ChangeHero)
                    {
                        _storyRun.ResetToHeroSelect();
                        _storyHeroSelectUI.Reset();
                    }
                    else if (act == StoryDefeatAction.MainMenu)
                    {
                        ReturnToMainMenu();
                    }
                    break;
                }
                case StoryFlowPhase.EndingScreen:
                {
                    StoryEndingAction act = _storyEndingUI.DrawVictoryEnding(_storyRun);
                    if (act == StoryEndingAction.PlayAgain)
                    {
                        BeginStoryRunWithHero(_storyRun.SelectedHeroId);
                    }
                    else if (act == StoryEndingAction.ChangeHero)
                    {
                        _storyRun.ResetToHeroSelect();
                        _storyHeroSelectUI.Reset();
                    }
                    else if (act == StoryEndingAction.MainMenu)
                    {
                        ReturnToMainMenu();
                    }
                    break;
                }
            }
        }

        private void BeginStoryRunWithHero(int heroId)
        {
            _storyRun.StartNewRun(heroId);
            var prologue = StoryDialogueDatabase.BuildPrologue(_storyRun.SelectedHeroId);
            _storyDialogueUI.BeginSequence(prologue, _storyRun.SelectedHeroId, StoryRunState.KEPALA_SEKOLAH_ID, 3);
        }

        private void BeginCurrentStoryStageDialogue()
        {
            ref readonly var st = ref _storyRun.CurrentStage;
            ApplyArenaBackdrop(st.ArenaIndex);
            if (Runner != null)
            {
                Runner.StopSession();
                Runner.PreviewCharacters(_storyRun.SelectedHeroId, st.OpponentId);
            }
            _storyRun.Phase = StoryFlowPhase.PreFightDialogue;
            var preLines = StoryDialogueDatabase.BuildPreFightDialogue(_storyRun.SelectedHeroId, in st);
            _storyDialogueUI.BeginSequence(preLines, _storyRun.SelectedHeroId, st.OpponentId, st.ArenaIndex);
        }

        private void LaunchCurrentStoryStageFight()
        {
            ref readonly var st = ref _storyRun.CurrentStage;
            _showingMatchResult = false;
            IsPaused = false;
            InCharacterSelect = false;
            _storyRun.Phase = StoryFlowPhase.Fighting;
            _p1TrailRatio = 1f;
            _p2TrailRatio = 1f;
            _p1GuardRatio = 1f;
            _p2GuardRatio = 1f;

            _p1Pick = _storyRun.SelectedHeroId;
            _p2Pick = st.OpponentId;
            _modeIndex = 0;
            _cpuDiffIndex = (int)st.Difficulty;

            ApplyArenaBackdrop(st.ArenaIndex);
            if (Destruction != null) Destruction.ResetDestruction();

            if (Runner != null)
            {
                Runner.IsPaused = false;
                Runner.StartVsCPU(_p1Pick, _p2Pick, st.Difficulty);
                if (_storyRun.PendingSuperMeterBonus > 0)
                {
                    Runner.ApplyStartingSuperBonus(_storyRun.PendingSuperMeterBonus);
                    _storyRun.PendingSuperMeterBonus = 0;
                }
            }
        }

        private void HandleStoryMatchEnded(int winner)
        {
            if (Runner != null) Runner.IsPaused = true;

            if (winner == 0)
            {
                _storyRun.CurrentStage.Cleared = true;
                ref readonly var st = ref _storyRun.CurrentStage;
                _storyRun.Phase = StoryFlowPhase.PostFightDialogue;
                var postLines = StoryDialogueDatabase.BuildPostFightDialogue(_storyRun.SelectedHeroId, in st);
                _storyDialogueUI.BeginSequence(postLines, _storyRun.SelectedHeroId, st.OpponentId, st.ArenaIndex);
            }
            else
            {
                _storyRun.TotalRetries++;
                _storyEndingUI.ResetSelection();
                _storyRun.Phase = StoryFlowPhase.DefeatOverlay;
            }
        }

        private void CompletePostFightDialogue()
        {
            if (_storyRun.CurrentStage.IsFinalBoss || _storyRun.CurrentStageIndex >= StoryRunState.TOTAL_STAGE_COUNT - 1)
            {
                if (Runner != null) Runner.StopSession();
                _storyEndingUI.ResetSelection();
                _storyRun.Phase = StoryFlowPhase.EndingScreen;
            }
            else
            {
                if (Runner != null) Runner.StopSession();
                _storyRun.CurrentStageIndex++;
                _storyRun.Phase = StoryFlowPhase.StageMap;
            }
        }
    }
}
