using UnityEngine;
using UnityEngine.SceneManagement;
using FightingGame.Netcode;
using FightingGame.Simulation;
using FightingGame.WebJoystick;

namespace FightingGame.View
{
    /// <summary>
    /// Reworked Comic Pop-Art Main Menu styled after the Paradigm Island / hand-drawn graphic novel reference:
    /// - Left column (~43%): white comic smoke-cloud panel, teal halftone patch, tilted HANTAM LETUP header,
    ///   6 skewed speech-bubble-tailed menu banners (warm comic yellow + coral-red KELUAR!) with witty subtext,
    ///   cartoon white gloved pointing hand indicator, and peeking comic dice.
    /// - Center gap & right margin: crisp, unblurred live rooftop stage backdrop + drifting embers.
    /// - Right-center column (~36%): two-tier KONTROL reference card (PEMAIN 1 & PEMAIN 2 / HP)
    ///   with stylized slate/cyan keycap diagrams, crisp white callout pills, and overlapping pastel-pink note.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private const string FIGHT_SCENE_NAME = "FightScene";
        private const float BG_WORLD_W = 16.0f;
        private const float BG_WORLD_H = 9.0f;

        private struct ComicMenuItem
        {
            public string Title;
            public string Subtext;
            public string IconGlyph;
            public float TiltDeg;
            public bool IsDangerRed;
        }

        private static readonly ComicMenuItem[] MenuItems =
        {
            new ComicMenuItem
            {
                Title = "STORY MODE!",
                Subtext = "Tembus 5 stage acak & hadapi Kepala Sekolah!",
                IconGlyph = "★",
                TiltDeg = -3.4f,
                IsDangerRed = false
            },
            new ComicMenuItem
            {
                Title = "LAWAN CPU!",
                Subtext = "Adu jotos cepat lawan AI paling sengit...",
                IconGlyph = "▶",
                TiltDeg = -2.1f,
                IsDangerRed = false
            },
            new ComicMenuItem
            {
                Title = "DUEL LOKAL!",
                Subtext = "Tantang temanmu di satu keyboard!",
                IconGlyph = "⚔",
                TiltDeg = -0.8f,
                IsDangerRed = false
            },
            new ComicMenuItem
            {
                Title = "ONLINE GGPO!",
                Subtext = "Rollback netcode mulus tanpa lag!",
                IconGlyph = "⚡",
                TiltDeg = 0.6f,
                IsDangerRed = false
            },
            new ComicMenuItem
            {
                Title = "JOYSTICK HP!",
                Subtext = "Scan QR, sulap HP jadi stik tempur!",
                IconGlyph = "◈",
                TiltDeg = 1.8f,
                IsDangerRed = false
            },
            new ComicMenuItem
            {
                Title = "KELUAR!",
                Subtext = "...seriusan? Baru juga mulai?",
                IconGlyph = "✖",
                TiltDeg = 3.8f,
                IsDangerRed = true
            }
        };

        private static bool _hasShownSplashOnce;

        public int SelectedIndex { get; private set; }
        public bool ShowCommandList { get; private set; }
        public bool ShowQrJoystick { get; private set; }
        public bool ShowTitleSplash { get; private set; }
        public bool HasReferenceBackdrop { get; private set; }
        public bool HasWavingFlag { get; private set; }
        public bool HasInteractiveLogo { get; private set; }
        public int ActiveEmberCount => _embers != null ? _embers.Length : 0;

        private Camera _cam;
        private Transform _stageRoot;
        private Transform _bgTransform;
        private Interactive3DLogo _logo3D;
        private Transform _logoGlow;
        private SpriteRenderer _logoGlowSr;
        private Texture2D _logoTex;

        private EmberParticle[] _embers;
        private Vector3 _camBasePos;
        private float _camBaseOrtho;
        private Vector2 _lastMenuMousePos = new Vector2(-999f, -999f);
        private float _handSmoothY = -1f;
        private float _splashElapsed;
        private float _menuEnterFlash;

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
                _cam.backgroundColor = ArcadeStyleUI.BgDark;
                _camBasePos = new Vector3(0f, 0f, -10f);
                _cam.transform.position = _camBasePos;
            }

            if (!_hasShownSplashOnce)
            {
                ShowTitleSplash = true;
                _hasShownSplashOnce = true;
                _splashElapsed = 0f;
            }

            BuildMainMenuStage();
            WebJoystickServer.EnsureInstance();
        }

        private void BuildMainMenuStage()
        {
            var editPreview = GameObject.Find("MainMenuEditPreview");
            if (editPreview != null)
            {
                editPreview.SetActive(false);
            }

            if (GameObject.Find("HantamLetupStage") != null) return;

            var stageGo = new GameObject("HantamLetupStage");
            _stageRoot = stageGo.transform;

            Texture2D bgTex = Resources.Load<Texture2D>("Stage/Stage_RooftopSenja_BG")
                           ?? Resources.Load<Texture2D>("UI/MainMenu_BG");
            HasReferenceBackdrop = bgTex != null;

            var bgGo = new GameObject("ArtworkBackdrop");
            bgGo.transform.SetParent(_stageRoot, false);
            _bgTransform = bgGo.transform;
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
                bgMat.color = ArcadeStyleUI.BgDark;
            }
            bgMr.sharedMaterial = bgMat;
            bgMr.sortingOrder = 0;

            _logoTex = Resources.Load<Texture2D>("UI/HantamLetup_ComicLogo")
                    ?? Resources.Load<Texture2D>("UI/MainMenu_Logo");
            if (_logoTex != null)
            {
                var logoGo = new GameObject("Interactive3DLogo_HantamLetup");
                logoGo.transform.SetParent(_stageRoot, false);
                float aspect = _logoTex.width / (float)Mathf.Max(1, _logoTex.height);
                float logoH = 3.55f;
                float logoW = logoH * aspect;
                logoGo.transform.localPosition = new Vector3(0f, 0.42f, -0.35f);

                _logo3D = logoGo.AddComponent<Interactive3DLogo>();
                _logo3D.ExtrusionLayers = 6;
                _logo3D.ExtrusionDepth = 0.16f;
                _logo3D.Initialize(_logoTex, logoW, logoH, _cam);
                _logo3D.OnLogoBurst = SpawnLogoImpactEmbers;
                HasInteractiveLogo = true;
            }

            _logoGlow = CreateSpriteFX("LogoFieryGlow", _stageRoot, FighterView.GetCircleSprite(),
                new Vector3(0f, 2.32f, -0.05f), new Vector3(7.5f, 4.0f, 1f),
                new Color(1.0f, 0.45f, 0.08f, 0.18f), 2, out _logoGlowSr);

            BuildEmberPool(44);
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
                float x = (float)(rng.NextDouble() * 16.0 - 8.0);
                float y = (float)(rng.NextDouble() * 9.0 - 4.5);
                float size = (float)(0.05 + rng.NextDouble() * 0.09);
                bool brightCore = rng.NextDouble() > 0.45;
                Color col = brightCore
                    ? new Color(1.0f, 0.98f, 0.73f, 0.90f)
                    : new Color(1.0f, 0.47f, 0.00f, 0.85f);

                Transform tf = CreateSpriteFX($"Ember_{i}", emberRoot, circle,
                    new Vector3(x, y, -0.08f), new Vector3(size * 1.4f, size * 0.85f, 1f),
                    col, 6, out SpriteRenderer sr);

                float vx = (float)(0.25 + rng.NextDouble() * 0.70) * (rng.NextDouble() > 0.3 ? 1f : -1f);
                float vy = (float)(0.50 + rng.NextDouble() * 1.05);
                tf.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vy, vx) * Mathf.Rad2Deg);

                _embers[i] = new EmberParticle
                {
                    Tf = tf,
                    Sr = sr,
                    Pos = new Vector3(x, y, -0.08f),
                    Vel = new Vector2(vx, vy),
                    BaseScale = size,
                    Phase = (float)(rng.NextDouble() * Mathf.PI * 2.0),
                    Speed = (float)(3.8 + rng.NextDouble() * 4.5),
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

            float screenAspect = Screen.width / Mathf.Max(1f, (float)Screen.height);
            float bgAspect = BG_WORLD_W / BG_WORLD_H;
            float baseSize = screenAspect >= bgAspect
                ? (BG_WORLD_W / screenAspect) * 0.5f
                : BG_WORLD_H * 0.5f;

            // Keep crisp 1:1 framing without over-zooming the background artwork!
            _camBaseOrtho = baseSize * 0.985f;
            float breathe = Mathf.Sin(Time.unscaledTime * 0.65f) * 0.02f;
            _cam.orthographicSize = _camBaseOrtho + breathe;

            float t = Time.unscaledTime;
            float mx = Mathf.Clamp((Input.mousePosition.x / Mathf.Max(1f, Screen.width)) * 2f - 1f, -1f, 1f);
            float my = Mathf.Clamp((Input.mousePosition.y / Mathf.Max(1f, Screen.height)) * 2f - 1f, -1f, 1f);
            float maxOffsetX = Mathf.Max(0.02f, (BG_WORLD_W * 0.5f) - (_cam.orthographicSize * screenAspect));
            float maxOffsetY = Mathf.Max(0.01f, (BG_WORLD_H * 0.5f) - _cam.orthographicSize);

            float driftX = Mathf.Sin(t * 0.25f) * Mathf.Min(0.18f, maxOffsetX * 0.65f);
            Vector3 targetPos = new Vector3(
                Mathf.Clamp(driftX + mx * 0.08f, -maxOffsetX, maxOffsetX),
                Mathf.Clamp(my * 0.04f, -maxOffsetY, maxOffsetY),
                -10f);

            _cam.transform.position = Vector3.Lerp(_cam.transform.position, targetPos, Time.unscaledDeltaTime * 4.0f);

            if (_logo3D != null)
            {
                _logo3D.gameObject.SetActive(ShowTitleSplash);
            }
        }

        private void UpdateAtmosphericEffects()
        {
            float t = Time.unscaledTime;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            if (_logoGlow != null)
            {
                _logoGlow.gameObject.SetActive(ShowTitleSplash);
            }

            if (_embers == null) return;
            for (int i = 0; i < _embers.Length; i++)
            {
                ref var e = ref _embers[i];
                float sway = Mathf.Sin(t * 2.2f + e.Phase) * 0.35f;
                e.Pos.x += (e.Vel.x + sway) * dt;
                e.Pos.y += e.Vel.y * dt;

                if (e.Pos.x > 8.2f) e.Pos.x = -8.2f;
                if (e.Pos.x < -8.2f) e.Pos.x = 8.2f;
                if (e.Pos.y > 4.7f) { e.Pos.y = -4.7f; e.Pos.x = ((e.Pos.x + 12f) % 16f) - 8f; }

                e.Tf.localPosition = e.Pos;
                float twinkle = 0.45f + 0.55f * Mathf.Sin(t * e.Speed + e.Phase);
                float sc = e.BaseScale * (0.75f + 0.45f * twinkle);
                e.Tf.localScale = new Vector3(sc * 1.45f, sc * 0.85f, 1f);
                e.Sr.color = new Color(e.BaseColor.r, e.BaseColor.g, e.BaseColor.b, e.BaseColor.a * twinkle);
            }
        }

        private void HandleKeyboardNavigation()
        {
            WebMenuInput.SampleOncePerFrame();
            MenuPlayerPulse web = WebMenuInput.Any;
            bool webPause = FightInputReader.ConsumeWebPauseToggle();

            if (ShowTitleSplash)
            {
                _splashElapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                // Ignore accidental key hold during first 0.25s of fade-in
                if (_splashElapsed > 0.25f && (Input.anyKeyDown || web.AnyPressed || webPause))
                {
                    DismissSplashToMainMenu();
                }
                return;
            }

            if (_menuEnterFlash > 0f)
            {
                _menuEnterFlash = Mathf.Max(0f, _menuEnterFlash - Time.unscaledDeltaTime * 3.8f);
            }

            if (ShowQrJoystick)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || webPause)
                {
                    ShowQrJoystick = false;
                }
                return;
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || web.Up)
            {
                SelectedIndex = (SelectedIndex - 1 + MenuItems.Length) % MenuItems.Length;
                if (_logo3D != null) _logo3D.TriggerMenuBump(-1);
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) || web.Down)
            {
                SelectedIndex = (SelectedIndex + 1) % MenuItems.Length;
                if (_logo3D != null) _logo3D.TriggerMenuBump(1);
            }
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) ||
                     Input.GetKeyDown(KeyCode.J) || web.Confirm)
            {
                ActivateMenuItem(SelectedIndex);
            }
            else if (Input.GetKeyDown(KeyCode.Escape) || web.Cancel)
            {
                ShowTitleSplash = true;
                _splashElapsed = 0.35f;
            }
        }

        private void DismissSplashToMainMenu()
        {
            ShowTitleSplash = false;
            _menuEnterFlash = 0.85f;
            SpawnLogoImpactEmbers(Vector3.zero);
        }

        public void ActivateMenuItem(int index)
        {
            SelectedIndex = Mathf.Clamp(index, 0, MenuItems.Length - 1);

            switch (SelectedIndex)
            {
                case 0: EnterStoryMode(); break;
                case 1: EnterFightScene(FightSessionMode.VsCPU); break;
                case 2: EnterFightScene(FightSessionMode.Local2P); break;
                case 3: EnterFightScene(FightSessionMode.GGPOOnline); break;
                case 4: ShowQrJoystick = !ShowQrJoystick; break;
                case 5: QuitApplication(); break;
            }
        }

        public void EnterStoryMode()
        {
            MatchLaunchConfig.SetStoryMode();
            SceneManager.LoadScene(FIGHT_SCENE_NAME);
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

        private void SpawnLogoImpactEmbers(Vector3 origin)
        {
            if (_embers == null || _embers.Length == 0) return;
            int burstCount = Mathf.Min(12, _embers.Length);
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
            ArcadeStyleUI.EnsureInit();
            ComicPopArtMenuTextures.EnsureBuilt();

            float w = Screen.width;
            float h = Screen.height;
            float scale = Mathf.Min(w / 1280f, h / 720f);

            if (ShowTitleSplash)
            {
                DrawTitleSplashOverlay(w, h, scale);
                return;
            }

            // Top-right utility buttons (Sound + Fullscreen + QR Pill)
            ArcadeStyleUI.DrawTopRightUtilities(w, scale);
            if (WebJoystickOverlayUI.DrawTopRightQrPill(w, scale))
            {
                ShowQrJoystick = !ShowQrJoystick;
            }

            if (ShowQrJoystick)
            {
                if (WebJoystickOverlayUI.DrawModal(w, h, scale, useSpeechBubbleBack: false, drawDimBackdrop: true))
                {
                    ShowQrJoystick = false;
                }
                return;
            }

            // 1. LEFT COMIC POP-ART MENU COLUMN (~42% width, matching reference!)
            DrawLeftComicMenuColumn(w, h, scale);

            // 2. RIGHT-CENTER "KONTROL" COMIC CARD (~35% width, matching reference!)
            DrawRightControlsPanel(w, h, scale);

            // Brief crisp comic flash when transitioning from Splash Screen into Main Menu
            if (_menuEnterFlash > 0.01f)
            {
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(1f, 0.96f, 0.78f, _menuEnterFlash * 0.55f));
            }
        }

        private void DrawLeftComicMenuColumn(float w, float h, float scale)
        {
            float colW = Mathf.Clamp(w * 0.42f, 370f * scale, 560f * scale);

            // Hand-drawn Nano Banana comic smoke-cloud + halftone panel backing the left column
            if (ComicPopArtMenuTextures.SmokeCloudPanel != null)
            {
                float panelW = ComicPopArtMenuTextures.HasNanoBananaLeftPanel ? colW + 115f * scale : colW + 46f * scale;
                GUI.DrawTexture(new Rect(-12f * scale, -6f * scale, panelW, h + 12f * scale),
                    ComicPopArtMenuTextures.SmokeCloudPanel, ScaleMode.StretchToFill);
            }

            // Fallback procedural halftone patch only if Nano Banana left panel isn't loaded
            if (!ComicPopArtMenuTextures.HasNanoBananaLeftPanel && ComicPopArtMenuTextures.HalftoneTeal != null)
            {
                GUI.DrawTexture(new Rect(-8f * scale, -8f * scale, colW * 0.96f, 152f * scale),
                    ComicPopArtMenuTextures.HalftoneTeal, ScaleMode.StretchToFill);
            }

            // Peeking hand-drawn 3D comic dice behind lower-right edge of menu stack (1:1 square, zero stretch!)
            if (ComicPopArtMenuTextures.ComicDie != null)
            {
                float dieSz = Mathf.Clamp(230f * scale, 150f, 285f);
                DrawRotatedTexture(new Rect(colW - dieSz * 0.62f, h * 0.54f, dieSz, dieSz), ComicPopArtMenuTextures.ComicDie, 6f);
            }

            // Big Bold Tilted Top-Left Comic Header ("HANTAM LETUP!") with generous headroom so it never clips
            Rect titleRect = new Rect(22f * scale, 18f * scale, colW + 24f * scale, 110f * scale);
            ArcadeStyleUI.DrawComicHeading(
                titleRect,
                "HANTAM LETUP!",
                Mathf.Clamp(Mathf.RoundToInt(84f * scale), 48, 108),
                -6.2f,
                ComicPopArtMenuTextures.ComicCream,
                strokePx: 6.2f * scale,
                hotDropShadow: true,
                align: TextAnchor.MiddleLeft);

            // Stacked Tilted Comic Speech-Bubble Banners
            float btnW = Mathf.Clamp(colW - 56f * scale, 300f * scale, 470f * scale);
            float btnH = Mathf.Clamp((h - 158f * scale) / MenuItems.Length - 5f * scale, 66f * scale, 90f * scale);
            float gap = Mathf.Clamp(5f * scale, 3f, 9f);
            float startX = 48f * scale;
            float startY = 128f * scale;

            Vector2 mousePos = Event.current.mousePosition;
            bool mouseMoved = (mousePos - _lastMenuMousePos).sqrMagnitude > 1.5f;
            if (mouseMoved && Event.current.type == EventType.Repaint)
            {
                _lastMenuMousePos = mousePos;
            }

            float targetHandY = startY + SelectedIndex * (btnH + gap) + btnH * 0.5f;
            if (_handSmoothY < 0f) _handSmoothY = targetHandY;
            _handSmoothY = Mathf.Lerp(_handSmoothY, targetHandY, Time.unscaledDeltaTime * 16f);

            for (int i = 0; i < MenuItems.Length; i++)
            {
                ComicMenuItem item = MenuItems[i];
                float rowY = startY + i * (btnH + gap);
                // Slight horizontal stagger for dynamic graphic-novel stack
                float staggerX = (i == SelectedIndex) ? 10f * scale : (i % 2 == 1 ? 6f * scale : 0f);
                Rect row = new Rect(startX + staggerX, rowY, btnW, btnH);

                if (mouseMoved && row.Contains(mousePos) && Event.current.type == EventType.Repaint)
                {
                    SelectedIndex = i;
                }

                bool selected = i == SelectedIndex;
                if (DrawComicSpeechMenuBanner(row, item, selected, scale))
                {
                    ActivateMenuItem(i);
                }
            }

            // Cartoon White Gloved Pointing Hand floating on left edge (1:1 square, zero stretch!)
            if (ComicPopArtMenuTextures.GlovedHand != null)
            {
                float handSz = Mathf.Clamp(88f * scale, 58f, 108f);
                float poke = Mathf.Sin(Time.unscaledTime * 7.5f) * 5f * scale;
                Rect handRect = new Rect(6f * scale + poke, _handSmoothY - handSz * 0.5f, handSz, handSz);
                DrawRotatedTexture(handRect, ComicPopArtMenuTextures.GlovedHand, MenuItems[SelectedIndex].TiltDeg * 0.6f);
            }
        }

        private bool DrawComicSpeechMenuBanner(Rect r, ComicMenuItem item, bool selected, float scale)
        {
            Matrix4x4 prevMatrix = GUI.matrix;
            float tilt = item.TiltDeg + (selected ? -0.8f : 0f);
            GUIUtility.RotateAroundPivot(tilt, r.center);

            Texture2D tex = item.IsDangerRed
                ? (selected ? ComicPopArtMenuTextures.BannerCoralHot : ComicPopArtMenuTextures.BannerCoral)
                : (selected ? ComicPopArtMenuTextures.BannerYellowHot : ComicPopArtMenuTextures.BannerYellow);

            if (tex != null)
            {
                GUI.DrawTexture(r, tex, ScaleMode.StretchToFill);
            }

            // Left Square Icon Badge (white box with thick black ink border)
            float iconSz = Mathf.Clamp(38f * scale, 26f, 46f);
            Rect iconBox = new Rect(r.x + r.width * 0.115f, r.y + 10f * scale, iconSz, iconSz);
            ArcadeStyleUI.DrawRect(new Rect(iconBox.x + 3f, iconBox.y + 3f, iconBox.width, iconBox.height), ComicPopArtMenuTextures.ComicInk);
            ArcadeStyleUI.DrawRect(iconBox, ComicPopArtMenuTextures.ComicCream);
            ArcadeStyleUI.DrawBorder(iconBox, ComicPopArtMenuTextures.ComicInk, 3.5f);
            ArcadeStyleUI.DrawBodyText(iconBox, item.IconGlyph, Mathf.Clamp(Mathf.RoundToInt(22f * scale), 14, 28),
                ComicPopArtMenuTextures.ComicInk, TextAnchor.MiddleCenter);

            // Bold All-Caps Comic Title (larger cream-white with heavy black outline)
            float textX = iconBox.xMax + 11f * scale;
            float textW = r.xMax - textX - 22f * scale;
            Rect titleR = new Rect(textX, r.y + 5f * scale, textW, r.height * 0.52f);
            ArcadeStyleUI.DrawComicHeading(
                titleR,
                item.Title,
                Mathf.Clamp(Mathf.RoundToInt(36f * scale), 22, 46),
                0f,
                ComicPopArtMenuTextures.ComicCream,
                strokePx: 3.8f * scale,
                hotDropShadow: false,
                align: TextAnchor.MiddleLeft);

            // Playful Black Handwritten Subtext below title
            Rect subR = new Rect(textX + 2f * scale, r.y + r.height * 0.54f, textW, r.height * 0.34f);
            ArcadeStyleUI.DrawBodyText(
                subR,
                item.Subtext,
                Mathf.Clamp(Mathf.RoundToInt(13.5f * scale), 9, 17),
                ComicPopArtMenuTextures.ComicInk,
                TextAnchor.MiddleLeft);

            GUI.matrix = prevMatrix;

            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private void DrawRightControlsPanel(float w, float h, float scale)
        {
            // Positioned on right-center leaving a clean vertical window in center for the live rooftop background
            float cardW = Mathf.Clamp(w * 0.355f, 340f * scale, 470f * scale);
            float cardH = Mathf.Clamp(h * 0.80f, 470f * scale, 590f * scale);
            float cardX = Mathf.Clamp(w * 0.565f, w - cardW - 56f * scale, w - cardW - 26f * scale);
            float cardY = Mathf.Clamp(62f * scale, 46f, 78f);
            Rect card = new Rect(cardX, cardY, cardW, cardH);

            // Hard comic drop shadow + outer black frame
            ArcadeStyleUI.DrawRect(new Rect(card.x + 7f * scale, card.y + 7f * scale, card.width, card.height), new Color(0f, 0f, 0f, 0.72f));
            ArcadeStyleUI.DrawRect(card, ComicPopArtMenuTextures.ComicInk);

            // Solid Black Top Header Bar ("KONTROL")
            float headH = Mathf.Clamp(66f * scale, 46f, 80f);
            Rect headRect = new Rect(card.x, card.y, card.width, headH);
            ArcadeStyleUI.DrawComicHeading(
                headRect,
                "KONTROL",
                Mathf.Clamp(Mathf.RoundToInt(48f * scale), 28, 60),
                0f,
                ComicPopArtMenuTextures.ComicCream,
                strokePx: 2.5f * scale,
                hotDropShadow: false);

            // Two stacked warm-yellow sub-cards inside the black frame
            float pad = 8f * scale;
            float innerW = card.width - pad * 2f;
            float subH = (card.height - headH - pad * 3f) * 0.5f;

            // --- TOP SUB-CARD: PEMAIN 1 (P1) ---
            Rect p1Card = new Rect(card.x + pad, headRect.yMax + pad * 0.5f, innerW, subH);
            DrawControlsSubCard(p1Card, "PEMAIN 1 (P1)", scale, isP1: true);

            // --- BOTTOM SUB-CARD: PEMAIN 2 / JOYSTICK HP ---
            Rect p2Card = new Rect(card.x + pad, p1Card.yMax + pad, innerW, subH);
            DrawControlsSubCard(p2Card, "PEMAIN 2 / JOYSTICK HP", scale, isP1: false);

            // --- OVERLAPPING PASTEL-PINK EDITOR'S NOTE AT BOTTOM-RIGHT (signature detail!) ---
            float noteW = Mathf.Clamp(cardW * 0.78f, 250f * scale, 365f * scale);
            float noteH = Mathf.Clamp(44f * scale, 32f, 54f);
            Rect noteRect = new Rect(card.xMax - noteW + 14f * scale, card.yMax - noteH * 0.52f, noteW, noteH);
            ArcadeStyleUI.DrawRect(new Rect(noteRect.x + 4f, noteRect.y + 4f, noteRect.width, noteRect.height), ComicPopArtMenuTextures.ComicInk);
            ArcadeStyleUI.DrawRect(noteRect, ComicPopArtMenuTextures.ComicPinkNote);
            ArcadeStyleUI.DrawBorder(noteRect, ComicPopArtMenuTextures.ComicInk, 2.5f);
            ArcadeStyleUI.DrawBodyText(
                new Rect(noteRect.x + 10f * scale, noteRect.y, noteRect.width - 16f * scale, noteRect.height),
                "★ Catatan: Menangkan 2 ronde · 99 dtk · Cancel: J → K → L → K+L!",
                Mathf.Clamp(Mathf.RoundToInt(12f * scale), 8, 15),
                ComicPopArtMenuTextures.ComicInk,
                TextAnchor.MiddleLeft);
        }

        private void DrawControlsSubCard(Rect r, string tagLabel, float scale, bool isP1)
        {
            ArcadeStyleUI.DrawRect(r, ComicPopArtMenuTextures.ComicYellow);
            ArcadeStyleUI.DrawBorder(r, ComicPopArtMenuTextures.ComicInk, 2.8f);

            // Black rectangular tag at top-left (matching GAMEPAD / KEYBOARD/MOUSE tags!)
            float tagW = Mathf.Clamp((tagLabel.Length * 9.5f + 22f) * scale, 125f * scale, r.width * 0.65f);
            float tagH = Mathf.Clamp(26f * scale, 20f, 32f);
            Rect tagR = new Rect(r.x + 12f * scale, r.y + 10f * scale, tagW, tagH);
            ArcadeStyleUI.DrawRect(tagR, ComicPopArtMenuTextures.ComicInk);
            ArcadeStyleUI.DrawBodyText(tagR, tagLabel, Mathf.Clamp(Mathf.RoundToInt(14.5f * scale), 10, 19),
                ComicPopArtMenuTextures.ComicCream, TextAnchor.MiddleCenter);

            // Left cluster: Stylized Slate-Blue / Cyan Keycaps; Right cluster: Crisp White Callout Pills
            float bodyY = tagR.yMax + 10f * scale;
            float bodyH = r.yMax - bodyY - 12f * scale;
            float rowH = bodyH / 4f;
            float keyColW = r.width * 0.38f;
            float pillX = r.x + keyColW + 18f * scale;
            float pillW = r.xMax - pillX - 12f * scale;

            string[,] rows = isP1
                ? new[,]
                {
                    { "W / A S D", "Lompat & Gerak (Tahan Mundur = Blok)" },
                    { "J  /  K", "Serangan Cepat & Berat (S+K Sapu)" },
                    { "L  /  W+L", "Jurus Spesial & Uppercut Anti-Air" },
                    { "K+L  /  T", "Ultimate 100% & Taunt (+40 ULT)" }
                }
                : new[,]
                {
                    { "↑ / ← ↓ →", "Lompat & Gerak Pemain 2" },
                    { "U / I / O", "Light, Heavy & Jurus Spesial P2" },
                    { "I+O  /  P", "Ultimate P2 & Taunt Provokasi" },
                    { "ESC / QR", "Jeda Match  ·  Main Pakai Stik HP" }
                };

            int keyFs = Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 17);
            int pillFs = Mathf.Clamp(Mathf.RoundToInt(12.5f * scale), 9, 16);

            for (int i = 0; i < 4; i++)
            {
                float ry = bodyY + i * rowH + 2f * scale;
                float rh = rowH - 6f * scale;

                // Stylized Slate/Cyan Keycap Badge
                Rect keyR = new Rect(r.x + 12f * scale, ry, keyColW - 8f * scale, rh);
                ArcadeStyleUI.DrawRect(new Rect(keyR.x + 2f, keyR.y + 2f, keyR.width, keyR.height), ComicPopArtMenuTextures.ComicInk);
                ArcadeStyleUI.DrawRect(keyR, i % 2 == 0 ? ComicPopArtMenuTextures.ComicKeyCyan : ComicPopArtMenuTextures.ComicKeySlate);
                ArcadeStyleUI.DrawBorder(keyR, ComicPopArtMenuTextures.ComicInk, 2f);
                ArcadeStyleUI.DrawBodyText(keyR, rows[i, 0], keyFs,
                    i % 2 == 0 ? ComicPopArtMenuTextures.ComicInk : ComicPopArtMenuTextures.ComicCream,
                    TextAnchor.MiddleCenter);

                // Thin black comic leader line connecting keycap to callout pill
                ArcadeStyleUI.DrawRect(new Rect(keyR.xMax, ry + rh * 0.5f - 1f, pillX - keyR.xMax, 2f), ComicPopArtMenuTextures.ComicInk);

                // Crisp White Callout Pill
                Rect pillR = new Rect(pillX, ry, pillW, rh);
                ArcadeStyleUI.DrawRect(pillR, ComicPopArtMenuTextures.ComicCream);
                ArcadeStyleUI.DrawBorder(pillR, ComicPopArtMenuTextures.ComicInk, 1.8f);
                ArcadeStyleUI.DrawBodyText(new Rect(pillR.x + 7f * scale, pillR.y, pillR.width - 12f * scale, pillR.height),
                    rows[i, 1], pillFs, ComicPopArtMenuTextures.ComicInk, TextAnchor.MiddleLeft);
            }
        }

        private static void DrawRotatedTexture(Rect r, Texture2D tex, float angleDeg)
        {
            Matrix4x4 prev = GUI.matrix;
            GUIUtility.RotateAroundPivot(angleDeg, r.center);
            GUI.DrawTexture(r, tex, ScaleMode.ScaleToFit);
            GUI.matrix = prev;
        }

        private void DrawTitleSplashOverlay(float w, float h, float scale)
        {
            // Subtle radial comic speedlines rotating behind the 3D Logo
            if (ArcadeStyleUI.SpeedLinesTex != null)
            {
                Matrix4x4 prevM = GUI.matrix;
                Color prevC = GUI.color;
                float sz = Mathf.Max(w, h) * 1.35f;
                GUIUtility.RotateAroundPivot(Time.unscaledTime * 14f, new Vector2(w * 0.5f, h * 0.44f));
                GUI.color = new Color(1f, 0.85f, 0.32f, 0.16f);
                GUI.DrawTexture(new Rect(w * 0.5f - sz * 0.5f, h * 0.44f - sz * 0.5f, sz, sz), ArcadeStyleUI.SpeedLinesTex, ScaleMode.StretchToFill);
                GUI.color = prevC;
                GUI.matrix = prevM;
            }

            // Sleek comic letterbox top & bottom cinema bars with warm gold trim
            float barH = Mathf.Clamp(30f * scale, 20f, 38f);
            ArcadeStyleUI.DrawRect(new Rect(0, 0, w, barH), ComicPopArtMenuTextures.ComicInk);
            ArcadeStyleUI.DrawRect(new Rect(0, barH, w, 3f * scale), ComicPopArtMenuTextures.ComicYellow);
            ArcadeStyleUI.DrawRect(new Rect(0, h - barH, w, barH), ComicPopArtMenuTextures.ComicInk);
            ArcadeStyleUI.DrawRect(new Rect(0, h - barH - 3f * scale, w, 3f * scale), ComicPopArtMenuTextures.ComicYellow);

            ArcadeStyleUI.DrawTopRightUtilities(w, scale);

            // Top presenter comic ribbon
            float topRibW = Mathf.Clamp(470f * scale, 300f, 560f);
            float topRibH = Mathf.Clamp(32f * scale, 24f, 40f);
            ArcadeStyleUI.DrawModeRibbon(
                new Rect((w - topRibW) * 0.5f, barH + 16f * scale, topRibW, topRibH),
                "PERTARUNGAN ANTAR SMA  ·  STORY MODE & GGPO",
                scale,
                -1.8f,
                ComicPopArtMenuTextures.ComicYellow);

            // Fallback crisp 2D logo if 3D logo isn't present
            if (_logo3D == null)
            {
                ArcadeStyleUI.DrawComicHeading(
                    new Rect(0, h * 0.24f, w, 120f * scale),
                    "HANTAM LETUP!",
                    Mathf.Clamp(Mathf.RoundToInt(96f * scale), 54, 124),
                    -4f,
                    ComicPopArtMenuTextures.ComicCream,
                    strokePx: 6f * scale,
                    hotDropShadow: true);
            }

            // Big Pulsing Comic Speech-Bubble "TEKAN TOMBOL APA SAJA / KLIK UNTUK MULAI!" Prompt
            float pulseScale = 1f + 0.035f * Mathf.Sin(Time.unscaledTime * 5.2f);
            float btnW = Mathf.Clamp(470f * scale, 310f, 570f) * pulseScale;
            float btnH = Mathf.Clamp(72f * scale, 50f, 88f) * pulseScale;
            Rect promptRect = new Rect((w - btnW) * 0.5f, h * 0.72f - btnH * 0.5f, btnW, btnH);

            Matrix4x4 prevMat = GUI.matrix;
            GUIUtility.RotateAroundPivot(-2.2f, promptRect.center);
            if (ComicPopArtMenuTextures.BannerYellowHot != null)
            {
                GUI.DrawTexture(promptRect, ComicPopArtMenuTextures.BannerYellowHot, ScaleMode.StretchToFill);
            }
            ArcadeStyleUI.DrawComicHeading(
                new Rect(promptRect.x + promptRect.width * 0.09f, promptRect.y + 4f * scale, promptRect.width * 0.84f, promptRect.height - 14f * scale),
                "KLIK / TEKAN ENTER UNTUK MULAI!",
                Mathf.Clamp(Mathf.RoundToInt(30f * scale), 18, 38),
                0f,
                ComicPopArtMenuTextures.ComicCream,
                strokePx: 3.6f * scale,
                hotDropShadow: false);
            GUI.matrix = prevMat;

            // Thick-outline Cartoon Gloved Hand pointing at the start prompt!
            if (ComicPopArtMenuTextures.GlovedHand != null)
            {
                float handSz = Mathf.Clamp(86f * scale, 56f, 106f);
                float poke = Mathf.Sin(Time.unscaledTime * 7f) * 6f * scale;
                DrawRotatedTexture(
                    new Rect(promptRect.x - handSz * 0.72f + poke, promptRect.center.y - handSz * 0.5f, handSz, handSz),
                    ComicPopArtMenuTextures.GlovedHand,
                    -3f);
            }

            // Bottom cinema bar credit / hint text
            ArcadeStyleUI.DrawBodyText(
                new Rect(0, h - barH, w, barH),
                "HANTAM LETUP  ·  TEKAN TOMBOL APA SAJA, KLIK LAYAR, ATAU STIK HP UNTUK MASUK MAIN MENU",
                Mathf.Clamp(Mathf.RoundToInt(13f * scale), 9, 16),
                ComicPopArtMenuTextures.ComicCream,
                TextAnchor.MiddleCenter);

            // Fullscreen click area (below top-right utilities) to enter Main Menu
            if (_splashElapsed > 0.25f && GUI.Button(new Rect(0, 62f * scale, w, h - 62f * scale), GUIContent.none, GUIStyle.none))
            {
                DismissSplashToMainMenu();
            }

            // Smooth fade-in from black on initial app startup (0.55s)
            if (_splashElapsed < 0.55f)
            {
                float alpha = 1f - (_splashElapsed / 0.55f);
                ArcadeStyleUI.DrawRect(new Rect(0, 0, w, h), new Color(0.03f, 0.02f, 0.06f, alpha));
            }
        }
    }
}
