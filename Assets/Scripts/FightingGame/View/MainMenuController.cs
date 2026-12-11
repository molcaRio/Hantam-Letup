using UnityEngine;
using UnityEngine.SceneManagement;
using FightingGame.Netcode;
using FightingGame.Simulation;

namespace FightingGame.View
{
    public class MainMenuController : MonoBehaviour
    {
        private const string FIGHT_SCENE_NAME = "FightScene";
        private const float BG_WORLD_W = 16f;
        private const float BG_WORLD_H = 9f;

        // Normalized interior of the artwork's copper menu frame (1024x576: x=368..655, y=321..486)
        private const float MENU_NORM_X0 = 374f / 1024f;
        private const float MENU_NORM_X1 = 650f / 1024f;
        private const float MENU_NORM_Y0 = 327f / 576f; // from top
        private const float MENU_NORM_Y1 = 481f / 576f; // from top

        private static readonly string[] MenuLabels =
        {
            "ARCADE (1P VS CPU)",
            "VERSUS (LOCAL 2P)",
            "SYNCTEST (ROLLBACK TEST)",
            "ONLINE (GGPO P2P)",
            "COMMAND LIST (HOW TO PLAY)",
            "EXIT GAME"
        };

        public int SelectedIndex { get; private set; }
        public bool ShowCommandList { get; private set; }
        public bool HasReferenceBackdrop { get; private set; }
        public bool HasWavingFlag { get; private set; }
        public bool HasInteractiveLogo { get; private set; }
        public int ActiveEmberCount => _embers != null ? _embers.Length : 0;

        private Camera _cam;
        private Transform _stageRoot;
        private Interactive3DLogo _logo3D;
        private Transform _logoGlow;
        private SpriteRenderer _logoGlowSr;
        private Transform _sunbeamA;
        private SpriteRenderer _sunbeamASr;
        private Transform _sunbeamB;
        private SpriteRenderer _sunbeamBSr;

        private EmberParticle[] _embers;
        private Vector3 _camBasePos;
        private float _camBaseOrtho;

        private Texture2D _whiteTex;
        private GUIStyle _menuItemStyle;
        private GUIStyle _menuSelectedStyle;
        private GUIStyle _popupTitleStyle;
        private GUIStyle _popupBodyStyle;

        private struct EmberParticle
        {
            public Transform Tf;
            public SpriteRenderer Sr;
            public Vector3 Pos;
            public Vector2 Vel;
            public float BaseScale;
            public float Phase;
            public float Speed;
            public Color BaseColor;
        }

        private void Awake()
        {
            Application.runInBackground = true;
            _cam = Camera.main;
            if (_cam != null)
            {
                _cam.orthographic = true;
                _camBasePos = new Vector3(0f, 0f, -10f);
                _cam.transform.position = _camBasePos;
            }

            BuildMainMenuStage();
        }

        private void BuildMainMenuStage()
        {
            // Hide static Edit Mode preview cleanly so live waving flag + 3D interactive logo take over in Play Mode
            var editPreview = GameObject.Find("MainMenuEditPreview");
            if (editPreview != null)
            {
                editPreview.SetActive(false);
            }

            if (GameObject.Find("HantamLetupStage") != null) return;

            var stageGo = new GameObject("HantamLetupStage");
            _stageRoot = stageGo.transform;

            // 1. Reference Artwork Background Quad (exact 16x9 world units)
            Texture2D bgTex = Resources.Load<Texture2D>("UI/MainMenu_BG");
            HasReferenceBackdrop = bgTex != null;

            var bgGo = new GameObject("ArtworkBackdrop");
            bgGo.transform.SetParent(_stageRoot, false);
            var bgMf = bgGo.AddComponent<MeshFilter>();
            var bgMr = bgGo.AddComponent<MeshRenderer>();
            bgMf.sharedMesh = CreateQuadMesh(BG_WORLD_W, BG_WORLD_H);
            Shader spriteShader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Texture");
            var bgMat = new Material(spriteShader);
            if (bgTex != null)
            {
                bgTex.wrapMode = TextureWrapMode.Clamp;
                bgMat.mainTexture = bgTex;
            }
            else
            {
                bgMat.color = new Color(0.10f, 0.06f, 0.12f, 1f);
            }
            bgMr.sharedMaterial = bgMat;
            bgMr.sortingOrder = 0;

            // 2. Animated Waving Bendera Merah Putih pinned to exact flagpole (x=753/1024, y=80/576)
            Texture2D flagTex = Resources.Load<Texture2D>("UI/MainMenu_Flag");
            if (flagTex != null)
            {
                var flagGo = new GameObject("WavingFlag_MerahPutih");
                flagGo.transform.SetParent(_stageRoot, false);
                float poleWorldX = (753.5f / 1024f - 0.5f) * BG_WORLD_W;
                float poleTopWorldY = (0.5f - 81f / 576f) * BG_WORLD_H;
                flagGo.transform.localPosition = new Vector3(poleWorldX, poleTopWorldY, -0.04f);

                var flag = flagGo.AddComponent<WavingFlagRenderer>();
                flag.Initialize(flagTex, 1.12f, 0.74f);
                HasWavingFlag = true;
            }

            // 2.5. Interactive 2D-looking-3D Extruded "HANTAM LETUP" Title Logo!
            //      Artwork crop was x=295..711 (center=503/1024), y=24..220 (center=122/576)
            Texture2D logoTex = Resources.Load<Texture2D>("UI/MainMenu_Logo");
            if (logoTex != null)
            {
                var logoGo = new GameObject("Interactive3DLogo_HantamLetup");
                logoGo.transform.SetParent(_stageRoot, false);
                float logoCenterX = (503f / 1024f - 0.5f) * BG_WORLD_W;
                float logoCenterY = (0.5f - 122f / 576f) * BG_WORLD_H;
                float logoWorldW = (416f / 1024f) * BG_WORLD_W * 1.04f;
                float logoWorldH = (196f / 576f) * BG_WORLD_H * 1.04f;
                logoGo.transform.localPosition = new Vector3(logoCenterX, logoCenterY, -0.35f);

                _logo3D = logoGo.AddComponent<Interactive3DLogo>();
                _logo3D.Initialize(logoTex, logoWorldW, logoWorldH, _cam);
                _logo3D.OnLogoBurst = SpawnLogoImpactEmbers;
                HasInteractiveLogo = true;
            }

            // 3. Atmospheric Sunset God-Rays & Fiery Explosion Title Glow
            _logoGlow = CreateSpriteFX("LogoFieryGlow", _stageRoot, FighterView.GetCircleSprite(),
                new Vector3(0f, 2.22f, -0.05f), new Vector3(7.2f, 3.8f, 1f),
                new Color(1.0f, 0.56f, 0.14f, 0.16f), 2, out _logoGlowSr);

            _sunbeamA = CreateSpriteFX("SunsetBeamA", _stageRoot, FighterView.GetWhiteSprite(),
                new Vector3(-1.4f, 1.8f, -0.06f), new Vector3(1.8f, 11.5f, 1f),
                new Color(1.0f, 0.74f, 0.30f, 0.045f), 3, out _sunbeamASr);
            _sunbeamA.localRotation = Quaternion.Euler(0f, 0f, -24f);

            _sunbeamB = CreateSpriteFX("SunsetBeamB", _stageRoot, FighterView.GetWhiteSprite(),
                new Vector3(1.9f, 1.6f, -0.06f), new Vector3(1.4f, 11.5f, 1f),
                new Color(1.0f, 0.62f, 0.22f, 0.04f), 3, out _sunbeamBSr);
            _sunbeamB.localRotation = Quaternion.Euler(0f, 0f, 22f);

            // 4. Floating Fiery Embers & Courtyard Sparks Pool
            BuildEmberPool(48);
        }

        private void BuildEmberPool(int count)
        {
            _embers = new EmberParticle[count];
            var emberRoot = new GameObject("EmberParticles").transform;
            emberRoot.SetParent(_stageRoot, false);

            var rng = new System.Random(2026);
            Sprite circle = FighterView.GetCircleSprite();

            for (int i = 0; i < count; i++)
            {
                float x = (float)(rng.NextDouble() * 17.0 - 8.5);
                float y = (float)(rng.NextDouble() * 10.0 - 5.0);
                float size = (float)(0.055 + rng.NextDouble() * 0.11);
                bool brightGold = rng.NextDouble() > 0.45;
                Color col = brightGold
                    ? new Color(1.0f, 0.84f, 0.28f, 0.88f)
                    : new Color(1.0f, 0.42f, 0.12f, 0.85f);

                Transform tf = CreateSpriteFX($"Ember_{i}", emberRoot, circle,
                    new Vector3(x, y, -0.08f), new Vector3(size * 1.9f, size * 0.65f, 1f),
                    col, 6, out SpriteRenderer sr);

                float vx = (float)(0.55 + rng.NextDouble() * 1.15);
                float vy = (float)(0.45 + rng.NextDouble() * 0.95);
                tf.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vy, vx) * Mathf.Rad2Deg);

                _embers[i] = new EmberParticle
                {
                    Tf = tf,
                    Sr = sr,
                    Pos = new Vector3(x, y, -0.08f),
                    Vel = new Vector2(vx, vy),
                    BaseScale = size,
                    Phase = (float)(rng.NextDouble() * Mathf.PI * 2.0),
                    Speed = (float)(3.5 + rng.NextDouble() * 4.5),
                    BaseColor = col
                };
            }
        }

        private static Transform CreateSpriteFX(string name, Transform parent, Sprite sprite, Vector3 pos, Vector3 scale, Color color, int order, out SpriteRenderer sr)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            return go.transform;
        }

        private static Mesh CreateQuadMesh(float w, float h)
        {
            float hw = w * 0.5f, hh = h * 0.5f;
            var m = new Mesh { name = "BackdropQuad" };
            m.vertices = new[]
            {
                new Vector3(-hw, -hh, 0f),
                new Vector3( hw, -hh, 0f),
                new Vector3(-hw,  hh, 0f),
                new Vector3( hw,  hh, 0f)
            };
            m.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };
            m.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            m.RecalculateNormals();
            return m;
        }

        private void Update()
        {
            UpdateCameraFramingAndParallax();
            UpdateAtmosphericEffects();
            HandleKeyboardNavigation();
        }

        private void UpdateCameraFramingAndParallax()
        {
            if (_cam == null) return;

            // Fit 16:9 artwork cleanly to fill the screen without cropping key art (cover with tiny breathing margin for parallax)
            float screenAspect = Screen.width / Mathf.Max(1f, (float)Screen.height);
            float bgAspect = BG_WORLD_W / BG_WORLD_H;
            float baseSize = screenAspect >= bgAspect
                ? (BG_WORLD_W / screenAspect) * 0.5f
                : BG_WORLD_H * 0.5f;

            // Keep full HANTAM LETUP logo & footer comfortably framed while leaving subtle parallax margin
            _camBaseOrtho = baseSize * 0.992f;
            float breathe = Mathf.Sin(Time.unscaledTime * 0.85f) * 0.015f;
            _cam.orthographicSize = _camBaseOrtho + breathe;

            float mx = Mathf.Clamp((Input.mousePosition.x / Mathf.Max(1f, Screen.width)) * 2f - 1f, -1f, 1f);
            float my = Mathf.Clamp((Input.mousePosition.y / Mathf.Max(1f, Screen.height)) * 2f - 1f, -1f, 1f);
            float maxOffsetX = Mathf.Max(0.01f, (BG_WORLD_W * 0.5f) - (_cam.orthographicSize * screenAspect));
            float maxOffsetY = Mathf.Max(0.01f, (BG_WORLD_H * 0.5f) - _cam.orthographicSize);

            Vector3 targetPos = new Vector3(
                Mathf.Clamp(mx * 0.10f, -maxOffsetX, maxOffsetX),
                Mathf.Clamp(my * 0.03f, -maxOffsetY, maxOffsetY),
                -10f);

            _cam.transform.position = Vector3.Lerp(_cam.transform.position, targetPos, Time.unscaledDeltaTime * 4.5f);
        }

        private void UpdateAtmosphericEffects()
        {
            float t = Time.unscaledTime;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            // Fiery explosion pulse behind HANTAM LETUP logo
            if (_logoGlow != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(t * 2.6f);
                float flicker = 0.5f + 0.5f * Mathf.Sin(t * 7.3f);
                float alpha = 0.10f + pulse * 0.08f + flicker * 0.03f;
                _logoGlowSr.color = new Color(1.0f, 0.54f + pulse * 0.12f, 0.14f, alpha);
                float s = 1f + pulse * 0.06f;
                _logoGlow.localScale = new Vector3(7.2f * s, 3.8f * s, 1f);
            }

            // Gentle drifting sunset god-rays
            if (_sunbeamA != null)
            {
                _sunbeamA.localPosition = new Vector3(-1.4f + Mathf.Sin(t * 0.45f) * 0.45f, 1.8f, -0.06f);
                _sunbeamASr.color = new Color(1.0f, 0.74f, 0.30f, 0.032f + 0.022f * Mathf.Sin(t * 1.1f));
            }
            if (_sunbeamB != null)
            {
                _sunbeamB.localPosition = new Vector3(1.9f + Mathf.Cos(t * 0.38f) * 0.45f, 1.6f, -0.06f);
                _sunbeamBSr.color = new Color(1.0f, 0.62f, 0.22f, 0.028f + 0.020f * Mathf.Cos(t * 0.9f));
            }

            // Drifting glowing embers across the sunset courtyard
            if (_embers == null) return;
            for (int i = 0; i < _embers.Length; i++)
            {
                ref var e = ref _embers[i];
                float sway = Mathf.Sin(t * 2.1f + e.Phase) * 0.35f;
                e.Pos.x += (e.Vel.x + sway) * dt;
                e.Pos.y += e.Vel.y * dt;

                if (e.Pos.x > 8.6f) e.Pos.x = -8.6f;
                if (e.Pos.y > 5.0f) { e.Pos.y = -5.0f; e.Pos.x = ((e.Pos.x + 12f) % 16f) - 8f; }

                e.Tf.localPosition = e.Pos;
                float twinkle = 0.45f + 0.55f * Mathf.Sin(t * e.Speed + e.Phase);
                float sc = e.BaseScale * (0.75f + 0.45f * twinkle);
                e.Tf.localScale = new Vector3(sc * 2.0f, sc * 0.65f, 1f);
                e.Sr.color = new Color(e.BaseColor.r, e.BaseColor.g, e.BaseColor.b, e.BaseColor.a * twinkle);
            }
        }

        private void HandleKeyboardNavigation()
        {
            if (ShowCommandList)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
                {
                    ShowCommandList = false;
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                SelectedIndex = (SelectedIndex - 1 + MenuLabels.Length) % MenuLabels.Length;
                if (_logo3D != null) _logo3D.TriggerMenuBump(-1);
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                SelectedIndex = (SelectedIndex + 1) % MenuLabels.Length;
                if (_logo3D != null) _logo3D.TriggerMenuBump(1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J))
            {
                ActivateMenuItem(SelectedIndex);
            }
        }

        public void ActivateMenuItem(int index)
        {
            SelectedIndex = Mathf.Clamp(index, 0, MenuLabels.Length - 1);

            switch (SelectedIndex)
            {
                case 0: EnterFightScene(FightSessionMode.VsCPU); break;
                case 1: EnterFightScene(FightSessionMode.Local2P); break;
                case 2: EnterFightScene(FightSessionMode.RollbackSyncTest); break;
                case 3: EnterFightScene(FightSessionMode.GGPOOnline); break;
                case 4: ShowCommandList = !ShowCommandList; break;
                case 5: QuitApplication(); break;
            }
        }

        public void EnterFightScene(FightSessionMode mode)
        {
            MatchLaunchConfig.SetSelection(mode, AIDifficulty.Normal);
            SceneManager.LoadScene(FIGHT_SCENE_NAME);
        }

        private static void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private Rect GetProjectedMenuRect()
        {
            if (_cam == null)
            {
                return new Rect(Screen.width * 0.36f, Screen.height * 0.56f, Screen.width * 0.28f, Screen.height * 0.27f);
            }

            Vector3 worldTL = new Vector3((MENU_NORM_X0 - 0.5f) * BG_WORLD_W, (0.5f - MENU_NORM_Y0) * BG_WORLD_H, 0f);
            Vector3 worldBR = new Vector3((MENU_NORM_X1 - 0.5f) * BG_WORLD_W, (0.5f - MENU_NORM_Y1) * BG_WORLD_H, 0f);

            Vector3 scrTL = _cam.WorldToScreenPoint(worldTL);
            Vector3 scrBR = _cam.WorldToScreenPoint(worldBR);

            float guiX = scrTL.x;
            float guiY = Screen.height - scrTL.y;
            float guiW = scrBR.x - scrTL.x;
            float guiH = (Screen.height - scrBR.y) - guiY;
            return new Rect(guiX, guiY, Mathf.Max(140f, guiW), Mathf.Max(110f, guiH));
        }

        private void EnsureStyles(int fontSize)
        {
            if (_whiteTex == null)
            {
                _whiteTex = new Texture2D(1, 1);
                _whiteTex.SetPixel(0, 0, Color.white);
                _whiteTex.Apply();
            }

            if (_menuItemStyle == null)
            {
                _menuItemStyle = new GUIStyle(GUI.skin.label)
                {
                    fontStyle = FontStyle.Bold,
                    wordWrap = false,
                    clipping = TextClipping.Overflow,
                    alignment = TextAnchor.MiddleLeft,
                    padding = new RectOffset(8, 6, 0, 0),
                    normal = { textColor = new Color(0.95f, 0.93f, 0.89f, 0.96f) }
                };
                _menuSelectedStyle = new GUIStyle(_menuItemStyle)
                {
                    normal = { textColor = new Color(1.00f, 0.92f, 0.42f, 1f) }
                };
                _popupTitleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 22,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = new Color(1.00f, 0.84f, 0.25f, 1f) }
                };
                _popupBodyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    wordWrap = true,
                    normal = { textColor = new Color(0.94f, 0.94f, 0.97f, 1f) }
                };
            }

            _menuItemStyle.fontSize = fontSize;
            _menuSelectedStyle.fontSize = fontSize + 1;
        }

        private void SpawnLogoImpactEmbers(Vector3 origin)
        {
            if (_embers == null || _embers.Length == 0) return;
            // Repurpose 10 embers to burst dramatically outward from the wiggled/punched 3D logo!
            int burstCount = Mathf.Min(10, _embers.Length);
            int startIdx = UnityEngine.Random.Range(0, _embers.Length);
            for (int k = 0; k < burstCount; k++)
            {
                int idx = (startIdx + k) % _embers.Length;
                float angle = (k / (float)burstCount) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.25f, 0.25f);
                float spd = UnityEngine.Random.Range(1.8f, 3.6f);
                _embers[idx].Pos = new Vector3(
                    origin.x + UnityEngine.Random.Range(-1.8f, 1.8f),
                    origin.y + UnityEngine.Random.Range(-0.6f, 0.6f),
                    -0.08f);
                _embers[idx].Vel = new Vector2(Mathf.Cos(angle) * spd, Mathf.Abs(Mathf.Sin(angle)) * spd + 0.8f);
            }
        }

        private void OnGUI()
        {
            Rect menuBox = GetProjectedMenuRect();
            int fontSize = Mathf.Clamp(Mathf.RoundToInt(Mathf.Min(menuBox.height / 13.6f, menuBox.width / 19.5f)), 10, 21);
            EnsureStyles(fontSize);

            float padX = menuBox.width * 0.035f;
            float padY = menuBox.height * 0.04f;
            float rowH = (menuBox.height - padY * 2f) / MenuLabels.Length;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6.0f);

            for (int i = 0; i < MenuLabels.Length; i++)
            {
                Rect row = new Rect(menuBox.x + padX, menuBox.y + padY + i * rowH, menuBox.width - padX * 2f, rowH - 2f);
                bool hovered = !ShowCommandList && row.Contains(Event.current.mousePosition);
                if (hovered && Event.current.type == EventType.Repaint)
                {
                    SelectedIndex = i;
                }

                bool selected = i == SelectedIndex;
                if (selected)
                {
                    // Glowing fiery amber selection bar matching the Hantam Letup reference design
                    DrawRect(new Rect(row.x - 2, row.y - 1, row.width + 4, row.height + 2),
                        new Color(1.0f, 0.48f, 0.14f, 0.72f + pulse * 0.25f));
                    DrawRect(row, new Color(0.42f, 0.14f, 0.06f, 0.92f));
                    DrawRect(new Rect(row.x, row.y, 4f, row.height), new Color(1.0f, 0.86f, 0.28f, 1f));
                }

                string prefix = selected ? "▶ " : "   ";
                if (GUI.Button(row, prefix + MenuLabels[i], selected ? _menuSelectedStyle : _menuItemStyle))
                {
                    if (!ShowCommandList)
                    {
                        ActivateMenuItem(i);
                    }
                }
            }

            if (ShowCommandList)
            {
                DrawCommandListPopup(Screen.width, Screen.height);
            }
        }

        private void DrawCommandListPopup(float w, float h)
        {
            float pw = Mathf.Min(650f, w - 40f);
            float ph = Mathf.Min(360f, h - 40f);
            Rect r = new Rect((w - pw) * 0.5f, (h - ph) * 0.5f, pw, ph);

            DrawRect(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, 0.72f));
            DrawRect(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), new Color(0.95f, 0.52f, 0.16f, 0.95f));
            DrawRect(r, new Color(0.08f, 0.06f, 0.08f, 0.97f));

            GUILayout.BeginArea(new Rect(r.x + 22f, r.y + 18f, r.width - 44f, r.height - 36f));
            GUILayout.Label("HANTAM LETUP — COMMAND LIST & CONTROLS", _popupTitleStyle);
            GUILayout.Space(12);
            GUILayout.Label(
                "PLAYER 1:  W/A/S/D (Move/Jump/Crouch)   |   J = Light   |   K = High Kick   |   L = Special   |   T = Taunt\n" +
                "PLAYER 2:  Arrow Keys                   |   U = Light   |   I = High Kick   |   O = Special   |   P = Taunt\n" +
                "BLOCK:     Hold BACK away from opponent while grounded (Hold DOWN+BACK for Low Guard).\n\n" +
                "SPECIAL MOTIONS, SWEEPS & COMBO CANCELS:\n" +
                "• LOW SWEEP:      S + K  (Down + Heavy — Trips opponent into Hard Knockdown!)\n" +
                "• DIVING HEAVY:   W + K  (Jump + Heavy — Airborne Diving Strike!)\n" +
                "• FIREBALL:       ↓ ↘ → + Attack  (or press L)\n" +
                "• RISING DRAGON:  → ↓ ↘ + Attack  (or W + L) — Invincible Anti-Air!\n" +
                "• ULTIMATE FIST:  ↓ ↘ → ↓ ↘ → + Attack  (or K + L when Super Meter = 100%)\n" +
                "• TAUNT PROVOKE:  T (P1) / P (P2) — Provoke opponent for +40 Super Meter!\n" +
                "• CANCEL CHAIN:   Light → High/Low Kick → Fireball / Uppercut → Ultimate!",
                _popupBodyStyle);

            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("CLOSE  (ESC / ENTER)", GUILayout.Width(200), GUILayout.Height(36)))
            {
                ShowCommandList = false;
            }
            GUILayout.FlexibleSpace();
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
