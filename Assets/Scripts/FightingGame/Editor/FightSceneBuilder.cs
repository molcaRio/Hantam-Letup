using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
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

            Debug.Log($"[FightSceneBuilder] Built {MainMenuScenePath} (index 0) and {ScenePath} (index 1). MainMenuScene is now active.");
        }

        [MenuItem("Tools/Fighting Game/Create MainMenuScene")]
        public static void CreateMainMenuSceneOnly()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.36f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.04f, 0.06f, 1f);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();

            var menuGo = new GameObject("MainMenuManager");
            menuGo.AddComponent<MainMenuController>();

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
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.3f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.08f, 0.14f, 1f);
            camGo.transform.position = new Vector3(0f, 2.2f, -10f);
            camGo.AddComponent<AudioListener>();

            var managerGo = new GameObject("FightManager");
            var runner = managerGo.AddComponent<FightGGPORunner>();
            runner.Mode = FightSessionMode.VsCPU;
            runner.CpuDifficulty = AIDifficulty.Normal;
            runner.P1CharacterId = 0; // Ryujin
            runner.P2CharacterId = 2; // Kumiko
            runner.AutoStartOnPlay = false;

            var controller = managerGo.AddComponent<FightStageController>();
            controller.Runner = runner;
            controller.MainCam = cam;
            controller.InCharacterSelect = true;

            EditorSceneManager.SaveScene(scene, ScenePath);
        }
    }
}
