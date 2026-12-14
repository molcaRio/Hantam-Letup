using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using FightingGame.Netcode;
using FightingGame.Simulation;
using FightingGame.View;

namespace FightingGame.Editor
{
    public static class FightSceneBuilder
    {
        public const string MainMenuScenePath = "Assets/Scenes/MainMenuScene.unity";
        public const string ScenePath = "Assets/Scenes/FightScene.unity";

        [MenuItem("Tools/Fighting Game/Build All Scenes (MainMenu + FightScene)")]
        public static void BuildAllScenes()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));

            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_BG.png");
            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_Flag.png");
            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_Logo.png");
            EnsureSpriteAsset("Assets/Resources/UI/HantamLetup_ComicLogo.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_RooftopSenja_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_SurabayaNeon_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_GerbangBali_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/SchoolCourtyard_BG.png");

            CreateFightSceneOnly();
            CreateMainMenuSceneOnly();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(ScenePath, true)
            };

            // Keep MainMenuScene open so pressing Play lands directly on Main Menu
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[FightSceneBuilder] Built {MainMenuScenePath} (index 0) and {ScenePath} (index 1) with visible Edit Mode assets.");
        }

        [MenuItem("Tools/Fighting Game/Create MainMenuScene")]
        public static void CreateMainMenuSceneOnly()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_BG.png");
            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_Flag.png");
            EnsureSpriteAsset("Assets/Resources/UI/MainMenu_Logo.png");
            EnsureSpriteAsset("Assets/Resources/UI/HantamLetup_ComicLogo.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_RooftopSenja_BG.png");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.46f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.047f, 0.035f, 0.078f, 1f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();

            var menuGo = new GameObject("MainMenuManager");
            menuGo.AddComponent<MainMenuController>();

            // Visible Edit Mode Main Menu assets (automatically hidden when Play Mode takes over)
            var previewRoot = new GameObject("MainMenuEditPreview");
            const float bgW = 16f;
            const float bgH = 9f;

            Sprite bgSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Stage/Stage_RooftopSenja_BG.png")
                       ?? AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/MainMenu_BG.png");
            if (bgSp != null)
            {
                CreateFittedSprite("MainMenuBackdrop", previewRoot.transform, bgSp,
                    new Vector3(0f, 0f, 0f), bgW, bgH, 0);
            }

            Sprite logoSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/HantamLetup_ComicLogo.png")
                         ?? AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/MainMenu_Logo.png");
            if (logoSp != null)
            {
                float logoAspect = logoSp.bounds.size.x / Mathf.Max(0.01f, logoSp.bounds.size.y);
                float logoH = 2.85f;
                float logoW = logoH * logoAspect;
                CreateFittedSprite("LogoPreview_HantamLetup", previewRoot.transform, logoSp,
                    new Vector3(0f, 2.20f, -0.35f), logoW, logoH, 4);
            }

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        [MenuItem("Tools/Fighting Game/Create FightScene")]
        public static void CreateFightScene()
        {
            CreateFightSceneOnly();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateFightSceneOnly()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_RooftopSenja_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_SurabayaNeon_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/Stage_GerbangBali_BG.png");
            EnsureSpriteAsset("Assets/Resources/Stage/SchoolCourtyard_BG.png");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.25f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.047f, 0.035f, 0.078f, 1f);
            camGo.transform.position = new Vector3(0f, 2.25f, -10f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>();

            // Persistent StageArena visible in Edit Mode AND reused directly in Play Mode!
            var arenaGo = new GameObject("StageArena");
            var destruction = arenaGo.AddComponent<StageDestructionController>();

            Sprite stageSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Stage/Stage_RooftopSenja_BG.png")
                          ?? AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Stage/SchoolCourtyard_BG.png");
            if (stageSp != null)
            {
                CreateFittedSprite("ArenaBackdrop", arenaGo.transform, stageSp,
                    new Vector3(0f, 3.25f, 4f), 21.60f, 12.15f, -20);
            }

            // Player 1 (Patriot) visible right on the school court in Edit Mode!
            var p1Go = new GameObject("Player1_View");
            p1Go.transform.position = new Vector3(-2.2f, 0f, 0f);
            var p1View = p1Go.AddComponent<FighterView>();
            AttachFighterEditPreview(p1Go.transform, "Assets/Resources/Sprites/Ryujin/Ryujin_Idle.png", 1f, 0);

            // Player 2 (Kumiko) visible right on the school court in Edit Mode!
            var p2Go = new GameObject("Player2_View");
            p2Go.transform.position = new Vector3(2.2f, 0f, 0f);
            var p2View = p2Go.AddComponent<FighterView>();
            AttachFighterEditPreview(p2Go.transform, "Assets/Resources/Sprites/Kumiko/Kumiko_Idle.png", -1f, 2);

            var managerGo = new GameObject("FightManager");
            var runner = managerGo.AddComponent<FightGGPORunner>();
            runner.Mode = FightSessionMode.VsCPU;
            runner.CpuDifficulty = AIDifficulty.Normal;
            runner.P1CharacterId = 0; // Patriot
            runner.P2CharacterId = 2; // Kumiko
            runner.AutoStartOnPlay = false;

            var controller = managerGo.AddComponent<FightStageController>();
            controller.Runner = runner;
            controller.P1View = p1View;
            controller.P2View = p2View;
            controller.MainCam = cam;
            controller.Destruction = destruction;
            controller.InCharacterSelect = true;

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void AttachFighterEditPreview(Transform fighterRoot, string sheetAssetPath, float facing, int characterId)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(sheetAssetPath);
            Sprite firstFrame = null;
            if (all != null)
            {
                foreach (var obj in all)
                {
                    if (obj is Sprite sp)
                    {
                        if (firstFrame == null || string.CompareOrdinal(sp.name, firstFrame.name) < 0)
                        {
                            firstFrame = sp;
                        }
                    }
                }
            }

            if (firstFrame == null) return;

            float visualScale = FighterSpriteLibrary.GetVisualScale(characterId);
            var previewGo = new GameObject("EditModePreview");
            previewGo.transform.SetParent(fighterRoot, false);
            previewGo.transform.localPosition = Vector3.zero;
            previewGo.transform.localScale = new Vector3(facing * visualScale, visualScale, 1f);

            var sr = previewGo.AddComponent<SpriteRenderer>();
            sr.sprite = firstFrame;
            sr.sortingOrder = 14;
        }

        private static void CreateFittedSprite(string objName, Transform parent, Sprite sprite, Vector3 pos, float targetW, float targetH, int order)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;

            float sw = Mathf.Max(0.01f, sprite.bounds.size.x);
            float sh = Mathf.Max(0.01f, sprite.bounds.size.y);
            go.transform.localScale = new Vector3(targetW / sw, targetH / sh, 1f);
        }

        private static void EnsureSpriteAsset(string path)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
            if (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.SaveAndReimport();
            }
        }
    }
}
