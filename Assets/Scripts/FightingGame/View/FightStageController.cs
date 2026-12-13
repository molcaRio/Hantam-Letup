using UnityEngine;
using UnityEngine.SceneManagement;
using FightingGame.Netcode;
using FightingGame.Simulation;

namespace FightingGame.View
{
    [RequireComponent(typeof(FightGGPORunner))]
    public class FightStageController : MonoBehaviour
    {
        private const float INV_SCALE = 1f / FightGameState.FIXED_SCALE;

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
        private int _modeIndex = 0; // 0=VsCPU, 1=Local2P, 2=SyncTest, 3=GGPO Online
        private int _cpuDiffIndex = 1; // Normal
        private int _ggpoSlot = 0;
        private string _localPortInput = "7000";
        private string _remoteIpInput = "127.0.0.1";
        private string _remotePortInput = "7001";

        private Transform _hitSpark;
        private SpriteRenderer _hitSparkSr;
        private float _p1TrailRatio = 1f;
        private float _p2TrailRatio = 1f;

        private Texture2D _whiteTex;
        private readonly CharacterSelectUI _charSelectUI = new CharacterSelectUI();
        private readonly PauseMenuUI _pauseMenuUI = new PauseMenuUI();
        private GUIStyle _headerStyle;
        private GUIStyle _rightHeaderStyle;
        private GUIStyle _timerStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _bannerStyle;
        private GUIStyle _comboStyle;
        private GUIStyle _meterLabelStyle;

        private void Awake()
        {
            if (Runner == null) Runner = GetComponent<FightGGPORunner>();
            if (MainCam == null) MainCam = Camera.main;

            if (MatchLaunchConfig.HasPendingSelection)
            {
                Runner.Mode = MatchLaunchConfig.SelectedMode;
                Runner.CpuDifficulty = MatchLaunchConfig.SelectedDifficulty;
                Runner.AutoStartOnPlay = false;
                InCharacterSelect = true;
                MatchLaunchConfig.HasPendingSelection = false;
            }

            _p1Pick = Runner.P1CharacterId;
            _p2Pick = Runner.P2CharacterId;
            _modeIndex = (int)Runner.Mode;
            _cpuDiffIndex = (int)Runner.CpuDifficulty;

            EnsureStageVisuals();
            EnsureFighters();
            EnsureHitSpark();
        }

        private void Start()
        {
            if (Runner != null && Runner.AutoStartOnPlay)
            {
                InCharacterSelect = false;
            }
            else if (Runner != null)
            {
                InCharacterSelect = true;
                Runner.PreviewCharacters(_p1Pick, _p2Pick);
            }
        }

        private void EnsureStageVisuals()
        {
            var existing = GameObject.Find("StageArena");
            if (existing != null)
            {
                Transform existingBg = existing.transform.Find("SchoolCourtyardBackdrop");
                SpriteRenderer existingBgSr = existingBg != null ? existingBg.GetComponent<SpriteRenderer>() : null;
                Destruction = existing.GetComponent<StageDestructionController>();
                if (Destruction == null) Destruction = existing.AddComponent<StageDestructionController>();
                Destruction.Initialize(existingBg, existingBgSr);
                return;
            }

            var arena = new GameObject("StageArena");
            Sprite bgSprite = Resources.Load<Sprite>("Stage/SchoolCourtyard_BG");
            Transform bgTf = null;
            SpriteRenderer bgSr = null;

            if (bgSprite != null)
            {
                // Exact 16:9 framing: bottom at y=-2.25, court floor y=-2.25..+0.71, fighters at y=0 stand right on court!
                const float bgW = 27.02f;
                const float bgH = 15.20f;
                var bgGo = new GameObject("SchoolCourtyardBackdrop");
                bgGo.transform.SetParent(arena.transform, false);
                bgGo.transform.localPosition = new Vector3(0f, 5.35f, 4f);
                bgSr = bgGo.AddComponent<SpriteRenderer>();
                bgSr.sprite = bgSprite;
                bgSr.sortingOrder = -20;

                float spriteW = bgSprite.bounds.size.x;
                float spriteH = bgSprite.bounds.size.y;
                bgGo.transform.localScale = new Vector3(
                    bgW / Mathf.Max(0.01f, spriteW),
                    bgH / Mathf.Max(0.01f, spriteH),
                    1f);
                bgTf = bgGo.transform;
            }
            else
            {
                float stageW = (FightSimulation.STAGE_HALF_WIDTH * 2f) * INV_SCALE;
                CreateBox("SkyBackdrop", arena.transform, new Vector3(0f, 3.6f, 6f),
                    new Vector3(stageW + 14f, 13f, 1f), new Color(0.07f, 0.09f, 0.16f, 1f), -30);
                CreateBox("FloorBase", arena.transform, new Vector3(0f, -1.2f, 0f),
                    new Vector3(stageW + 12f, 2.4f, 1f), new Color(0.16f, 0.18f, 0.24f, 1f), -10);
            }

            // Attach & initialize Ultimate Attack destructive environment system
            Destruction = arena.AddComponent<StageDestructionController>();
            Destruction.Initialize(bgTf, bgSr);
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
            _hitSparkSr.sprite = FighterView.GetCircleSprite();
            _hitSparkSr.sortingOrder = 25;
            go.SetActive(false);
        }

        private static void CreateBox(string objName, Transform parent, Vector3 pos, Vector3 scale, Color color, int order)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = FighterView.GetWhiteSprite();
            sr.color = color;
            sr.sortingOrder = order;
        }

        public void PauseGame(int defaultSelection = 6)
        {
            if (InCharacterSelect) return;
            IsPaused = true;
            if (Runner != null) Runner.IsPaused = true;
            _pauseMenuUI.Open(defaultSelection);
        }

        public void ResumeGame()
        {
            IsPaused = false;
            if (Runner != null) Runner.IsPaused = false;
        }

        public void LaunchMatchFromSelect()
        {
            ResumeGame();
            InCharacterSelect = false;
            _p1TrailRatio = 1f;
            _p2TrailRatio = 1f;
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
            ResumeGame();
            Runner.StopSession();
            InCharacterSelect = true;
            if (Destruction != null) Destruction.ResetDestruction();
            Runner.PreviewCharacters(_p1Pick, _p2Pick);
        }

        public void ReturnToMainMenu()
        {
            ResumeGame();
            if (Runner != null) Runner.StopSession();
            SceneManager.LoadScene("MainMenuScene");
        }

        private void OnDestroy()
        {
            if (Runner != null) Runner.IsPaused = false;
        }

        private void Update()
        {
            // Press ESC during an active match to open the Pause Menu (PauseMenuUI handles ESC while open)
            if (!InCharacterSelect && !IsPaused && Input.GetKeyDown(KeyCode.Escape))
            {
                PauseGame();
            }
        }

        private void LateUpdate()
        {
            if (Runner == null) return;

            var s = Runner.State;
            P1View.ApplyState(in s.P1, ShowHitboxes);
            P2View.ApplyState(in s.P2, ShowHitboxes);

            // Hit / Block / Super / Ground Impact Dust burst
            bool showSpark = s.HitSparkFrames > 0;
            _hitSpark.gameObject.SetActive(showSpark);
            if (showSpark)
            {
                float progress = 1f - (s.HitSparkFrames / 16f);
                _hitSpark.position = new Vector3(s.HitSparkX * INV_SCALE, s.HitSparkY * INV_SCALE, 0f);
                if (s.HitSparkBlocked == 3)
                {
                    // Ground impact dust ring!
                    _hitSparkSr.sprite = FighterView.GetCircleSprite();
                    float dustW = 1.85f * (0.7f + progress * 0.8f);
                    float dustH = 0.58f * (0.8f + progress * 0.4f);
                    _hitSpark.localScale = new Vector3(dustW, dustH, 1f);
                    _hitSparkSr.color = new Color(0.86f, 0.82f, 0.74f, Mathf.Clamp01(s.HitSparkFrames / 12f) * 0.78f);
                }
                else
                {
                    Sprite[] vfxFrames = (s.HitSparkBlocked != 1) ? FighterSpriteLibrary.GetHitVfxFrames() : null;
                    if (vfxFrames != null && vfxFrames.Length > 0)
                    {
                        int vIdx = Mathf.Clamp(Mathf.FloorToInt(progress * vfxFrames.Length), 0, vfxFrames.Length - 1);
                        _hitSparkSr.sprite = vfxFrames[vIdx];
                        float vScale = s.HitSparkBlocked == 2 ? 1.85f : 1.15f;
                        _hitSpark.localScale = new Vector3(vScale, vScale, 1f);
                        _hitSparkSr.color = Color.white;
                    }
                    else
                    {
                        _hitSparkSr.sprite = FighterView.GetCircleSprite();
                        float baseSize = s.HitSparkBlocked == 2 ? 2.4f : 1.15f;
                        float size = baseSize * (0.65f + progress * 0.9f);
                        _hitSpark.localScale = new Vector3(size, size, 1f);
                        Color sparkCol = s.HitSparkBlocked == 1
                            ? new Color(0.35f, 0.85f, 1f, 0.85f)
                            : (s.HitSparkBlocked == 2 ? new Color(1f, 0.92f, 0.25f, 0.95f) : new Color(1f, 0.55f, 0.15f, 0.9f));
                        _hitSparkSr.color = sparkCol;
                    }
                }
            }

            // Smooth HP damage trail (freezes while paused)
            if (!IsPaused)
            {
                float p1Target = Mathf.Clamp01(s.P1.Health / (float)Mathf.Max(1, s.P1.MaxHealth));
                float p2Target = Mathf.Clamp01(s.P2.Health / (float)Mathf.Max(1, s.P2.MaxHealth));
                _p1TrailRatio = p1Target > _p1TrailRatio ? p1Target : Mathf.MoveTowards(_p1TrailRatio, p1Target, Time.deltaTime * 0.55f);
                _p2TrailRatio = p2Target > _p2TrailRatio ? p2Target : Mathf.MoveTowards(_p2TrailRatio, p2Target, Time.deltaTime * 0.55f);
            }

            // Observe state for Ultimate Attack environmental destruction FX (freezes while paused)
            if (Destruction != null && !InCharacterSelect && !IsPaused)
            {
                Destruction.ObserveState(in s, Time.deltaTime);
            }

            // Dynamic fighting camera + hitstop & Ultimate destruction shake (freezes while paused)
            if (MainCam != null && !IsPaused)
            {
                float p1x = s.P1.PosX * INV_SCALE;
                float p2x = s.P2.PosX * INV_SCALE;
                float midX = Mathf.Clamp((p1x + p2x) * 0.5f, -2.6f, 2.6f);
                float dist = Mathf.Abs(p2x - p1x);
                float targetSize = InCharacterSelect ? 4.3f : Mathf.Clamp(3.4f + dist * 0.19f, 3.8f, 4.75f);
                float targetCamY = Mathf.Lerp(2.15f, 2.40f, Mathf.Clamp01((targetSize - 3.8f) / 0.95f));

                bool shakeActive = s.HitstopFrames > 0 || (s.HitSparkBlocked == 3 && s.HitSparkFrames > 5);
                float shakeX = shakeActive ? Mathf.Sin(Time.time * 90f) * 0.08f : 0f;
                float shakeY = shakeActive ? Mathf.Cos(Time.time * 80f) * 0.06f : 0f;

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

        private void EnsureGuiStyles()
        {
            if (_whiteTex == null)
            {
                _whiteTex = new Texture2D(1, 1);
                _whiteTex.SetPixel(0, 0, Color.white);
                _whiteTex.Apply();
            }

            if (_headerStyle == null)
            {
                _headerStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                _rightHeaderStyle = new GUIStyle(_headerStyle) { alignment = TextAnchor.UpperRight };
                _timerStyle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.9f, 0.35f, 1f) } };
                _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, normal = { textColor = new Color(0.88f, 0.92f, 0.98f, 1f) } };
                _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.88f, 0.28f, 1f) } };
                _bannerStyle = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.92f, 0.25f, 1f) } };
                _comboStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.78f, 0.18f, 1f) } };
                _meterLabelStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            }
        }

        private void OnGUI()
        {
            if (Runner == null) return;
            EnsureGuiStyles();

            if (InCharacterSelect)
            {
                DrawCharacterSelectOverlay();
                return;
            }

            DrawMatchHUD();

            if (IsPaused)
            {
                bool destEnabled = Destruction == null || Destruction.EffectsEnabled;
                PauseMenuAction pauseAction = _pauseMenuUI.Draw(
                    Runner.State,
                    Runner.Mode,
                    ref _cpuDiffIndex,
                    ref ShowHitboxes,
                    ref destEnabled);

                Runner.CpuDifficulty = (AIDifficulty)_cpuDiffIndex;
                if (Destruction != null) Destruction.EffectsEnabled = destEnabled;

                if (pauseAction == PauseMenuAction.Resume)
                {
                    ResumeGame();
                }
                else if (pauseAction == PauseMenuAction.RestartMatch)
                {
                    ResumeGame();
                    if (Destruction != null) Destruction.ResetDestruction();
                    Runner.ResetMatch();
                }
                else if (pauseAction == PauseMenuAction.CharacterSelect)
                {
                    OpenCharacterSelect();
                }
                else if (pauseAction == PauseMenuAction.ReturnToMainMenu)
                {
                    ReturnToMainMenu();
                }
            }
        }

        private void DrawCharacterSelectOverlay()
        {
            bool fightNow = _charSelectUI.Draw(
                ref _modeIndex,
                ref _cpuDiffIndex,
                ref _p1Pick,
                ref _p2Pick,
                ref _ggpoSlot,
                ref _localPortInput,
                ref _remoteIpInput,
                ref _remotePortInput,
                out bool backToMenu);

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

            // Super Flash Cinematic Overlay
            if (s.SuperFlashFrames > 0)
            {
                DrawRect(new Rect(0, 0, Screen.width, Screen.height), new Color(0.02f, 0.04f, 0.14f, 0.55f));
                string who = s.SuperFlashOwner == 0 ? p1Prof.Name : p2Prof.Name;
                GUI.Label(new Rect(0, Screen.height * 0.28f, Screen.width, 64), $"{who} — SUPER ART!!", _bannerStyle);
            }

            float w = Screen.width;
            float margin = 24f;
            float timerW = 88f;
            float barW = Mathf.Max(140f, (w - margin * 2f - timerW - 24f) * 0.5f);
            float barH = 26f;
            float topY = IsPaused ? (56f * Mathf.Min(w / 1280f, Screen.height / 720f)) : 16f;

            // P1 Portrait + HP Bar + Damage Trail
            Texture2D p1Port = FighterSpriteLibrary.GetPortrait(s.P1.CharacterId);
            float p1BarStart = margin;
            float p1BarWidth = barW;
            if (p1Port != null)
            {
                Rect p1PortRect = new Rect(margin - 2, topY - 4, 54f, 58f);
                DrawRect(new Rect(p1PortRect.x - 2, p1PortRect.y - 2, p1PortRect.width + 4, p1PortRect.height + 4), new Color(0.95f, 0.78f, 0.22f, 1f));
                DrawRect(p1PortRect, new Color(0.08f, 0.10f, 0.18f, 0.95f));
                GUI.DrawTexture(p1PortRect, p1Port, ScaleMode.ScaleToFit);
                p1BarStart += 62f;
                p1BarWidth = Mathf.Max(100f, barW - 62f);
            }

            float p1Ratio = Mathf.Clamp01(s.P1.Health / (float)Mathf.Max(1, s.P1.MaxHealth));
            DrawRect(new Rect(p1BarStart - 2, topY - 2, p1BarWidth + 4, barH + 4), Color.black);
            DrawRect(new Rect(p1BarStart, topY, p1BarWidth, barH), new Color(0.20f, 0.06f, 0.08f, 1f));
            DrawRect(new Rect(p1BarStart + p1BarWidth * (1f - _p1TrailRatio), topY, p1BarWidth * _p1TrailRatio, barH), new Color(0.98f, 0.72f, 0.18f, 1f));
            DrawRect(new Rect(p1BarStart + p1BarWidth * (1f - p1Ratio), topY, p1BarWidth * p1Ratio, barH), p1Prof.PrimaryColor);
            GUI.Label(new Rect(p1BarStart + 4, topY + barH + 3, p1BarWidth, 22),
                $"P1 {p1Prof.Name}  ({s.P1.Health}/{s.P1.MaxHealth})   Wins: {s.P1.RoundsWon}", _headerStyle);

            // P1 Super Meter
            float meterW = p1BarWidth * 0.78f;
            float p1MeterRatio = Mathf.Clamp01(s.P1.SuperMeter / (float)FightGameState.MAX_SUPER_METER);
            bool p1Full = s.P1.SuperMeter >= FightGameState.MAX_SUPER_METER;
            Rect p1MeterRect = new Rect(p1BarStart, topY + barH + 26, meterW, 16f);
            DrawRect(new Rect(p1MeterRect.x - 1, p1MeterRect.y - 1, p1MeterRect.width + 2, p1MeterRect.height + 2), Color.black);
            DrawRect(p1MeterRect, new Color(0.10f, 0.12f, 0.18f, 0.9f));
            DrawRect(new Rect(p1MeterRect.x, p1MeterRect.y, p1MeterRect.width * p1MeterRatio, p1MeterRect.height),
                p1Full ? new Color(1f, 0.86f, 0.18f, 1f) : p1Prof.EnergyColor);
            GUI.Label(p1MeterRect, p1Full ? "SUPER READY! (K+L)" : $"SUPER {(int)(p1MeterRatio * 100)}%", _meterLabelStyle);

            // Timer
            int seconds = Mathf.CeilToInt(s.RoundTimerFrames / 60f);
            Rect timerRect = new Rect((w - timerW) * 0.5f, topY - 4, timerW, 44);
            DrawRect(timerRect, new Color(0.07f, 0.09f, 0.15f, 0.92f));
            GUI.Label(timerRect, seconds.ToString("00"), _timerStyle);

            // P2 Portrait + HP Bar + Damage Trail
            Texture2D p2Port = FighterSpriteLibrary.GetPortrait(s.P2.CharacterId);
            float p2BarW = barW;
            float p2X = w - margin - barW;
            if (p2Port != null)
            {
                Rect p2PortRect = new Rect(w - margin - 52f, topY - 4, 54f, 58f);
                DrawRect(new Rect(p2PortRect.x - 2, p2PortRect.y - 2, p2PortRect.width + 4, p2PortRect.height + 4), new Color(0.95f, 0.78f, 0.22f, 1f));
                DrawRect(p2PortRect, new Color(0.08f, 0.10f, 0.18f, 0.95f));
                GUI.DrawTexture(p2PortRect, p2Port, ScaleMode.ScaleToFit);
                p2BarW = Mathf.Max(100f, barW - 62f);
            }

            float p2Ratio = Mathf.Clamp01(s.P2.Health / (float)Mathf.Max(1, s.P2.MaxHealth));
            DrawRect(new Rect(p2X - 2, topY - 2, p2BarW + 4, barH + 4), Color.black);
            DrawRect(new Rect(p2X, topY, p2BarW, barH), new Color(0.20f, 0.06f, 0.08f, 1f));
            DrawRect(new Rect(p2X, topY, p2BarW * _p2TrailRatio, barH), new Color(0.98f, 0.72f, 0.18f, 1f));
            DrawRect(new Rect(p2X, topY, p2BarW * p2Ratio, barH), p2Prof.PrimaryColor);
            GUI.Label(new Rect(p2X, topY + barH + 3, p2BarW - 4, 22),
                $"Wins: {s.P2.RoundsWon}   ({s.P2.Health}/{s.P2.MaxHealth})  {p2Prof.Name} P2", _rightHeaderStyle);

            // P2 Super Meter
            float p2MeterW = p2BarW * 0.78f;
            float p2MeterRatio = Mathf.Clamp01(s.P2.SuperMeter / (float)FightGameState.MAX_SUPER_METER);
            bool p2Full = s.P2.SuperMeter >= FightGameState.MAX_SUPER_METER;
            Rect p2MeterRect = new Rect(p2X + p2BarW - p2MeterW, topY + barH + 26, p2MeterW, 16f);
            DrawRect(new Rect(p2MeterRect.x - 1, p2MeterRect.y - 1, p2MeterRect.width + 2, p2MeterRect.height + 2), Color.black);
            DrawRect(p2MeterRect, new Color(0.10f, 0.12f, 0.18f, 0.9f));
            DrawRect(new Rect(p2MeterRect.x + p2MeterRect.width * (1f - p2MeterRatio), p2MeterRect.y, p2MeterRect.width * p2MeterRatio, p2MeterRect.height),
                p2Full ? new Color(1f, 0.86f, 0.18f, 1f) : p2Prof.EnergyColor);
            GUI.Label(p2MeterRect, p2Full ? "SUPER READY!" : $"SUPER {(int)(p2MeterRatio * 100)}%", _meterLabelStyle);

            // Combo Counters
            if (s.P1.ComboDisplayTimer > 0 && s.P1.LastComboDealt >= 2)
            {
                GUI.Label(new Rect(margin, topY + 82, 260, 42), $"{s.P1.LastComboDealt} HITS COMBO!", _comboStyle);
            }
            if (s.P2.ComboDisplayTimer > 0 && s.P2.LastComboDealt >= 2)
            {
                GUI.Label(new Rect(w - margin - 260, topY + 82, 260, 42), $"{s.P2.LastComboDealt} HITS COMBO!", _comboStyle);
            }

            // Round Over Banner
            if (s.RoundOverFrames > 0)
            {
                string msg = s.MatchWinner == 0 ? $"{p1Prof.Name} WINS MATCH!"
                           : s.MatchWinner == 1 ? $"{p2Prof.Name} WINS MATCH!"
                           : "K.O. — ROUND OVER";
                GUI.Label(new Rect(0, Screen.height * 0.34f, w, 64), msg, _bannerStyle);
            }

            // Bottom Control & Telemetry Footer (hidden while Pause Menu's bottom description bar is shown)
            if (IsPaused) return;

            float panelH = 68f;
            Rect footer = new Rect(14, Screen.height - panelH - 10, w - 28, panelH);
            DrawRect(footer, new Color(0.05f, 0.07f, 0.12f, 0.86f));

            GUILayout.BeginArea(new Rect(footer.x + 10, footer.y + 7, footer.width - 20, footer.height - 12));
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Frame: {s.FrameNumber} | R{s.RoundNumber} | {Runner.StatusText} | Ping: {Runner.LastPingMs}ms | Rollbacks: {Runner.RollbackCount} | {Runner.PluginVersionText}", _labelStyle);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Pause (Esc)", GUILayout.Width(88))) PauseGame();
            if (GUILayout.Button("Main Menu", GUILayout.Width(86))) ReturnToMainMenu();
            if (GUILayout.Button("Char Select", GUILayout.Width(90))) OpenCharacterSelect();
            if (GUILayout.Button("Restart", GUILayout.Width(68)))
            {
                if (Destruction != null) Destruction.ResetDestruction();
                Runner.ResetMatch();
            }
            ShowHitboxes = GUILayout.Toggle(ShowHitboxes, " Hitboxes", GUILayout.Width(82));
            GUILayout.FlexibleSpace();
            GUILayout.Label("P1: WASD + J(Light)/K(Heavy)/L(Fireball) | W+L or →↓↘(Uppercut) | K+L(Super) | ESC=Pause", _labelStyle);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawRect(Rect rect, Color color)
        {
            Color prev = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _whiteTex);
            GUI.color = prev;
        }
    }
}
