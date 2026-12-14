using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FightingGame.Editor
{
    public static class WebGLBuilder
    {
        private const string OutputDir = "Build/WebGL";

        [MenuItem("Tools/Fighting Game/Build WebGL")]
        public static void BuildWebGLMenu()
        {
            BuildWebGLInternal(exitOnComplete: false);
        }

        public static void BuildWebGLCommandLine()
        {
            BuildWebGLInternal(exitOnComplete: true);
        }

        private static void BuildWebGLInternal(bool exitOnComplete)
        {
            try
            {
                string fullOutput = Path.GetFullPath(OutputDir);
                Directory.CreateDirectory(fullOutput);

                PlayerSettings.runInBackground = true;
                PlayerSettings.defaultWebScreenWidth = 1280;
                PlayerSettings.defaultWebScreenHeight = 720;
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.decompressionFallback = true;
                PlayerSettings.WebGL.dataCaching = true;

                string[] scenes =
                {
                    "Assets/Scenes/MainMenuScene.unity",
                    "Assets/Scenes/FightScene.unity"
                };

                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = fullOutput,
                    target = BuildTarget.WebGL,
                    options = BuildOptions.None
                };

                Debug.Log($"[WebGLBuilder] Starting WebGL build to: {fullOutput}");
                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;

                if (summary.result == BuildResult.Succeeded)
                {
                    Debug.Log($"[WebGLBuilder] WebGL Build SUCCEEDED! Output: {fullOutput} ({summary.totalSize} bytes, {summary.totalTime.TotalSeconds:F1}s)");
                    if (exitOnComplete) EditorApplication.Exit(0);
                }
                else
                {
                    Debug.LogError($"[WebGLBuilder] WebGL Build FAILED: {summary.result} (Errors: {summary.totalErrors})");
                    if (exitOnComplete) EditorApplication.Exit(1);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[WebGLBuilder] Exception during WebGL build: {ex}");
                if (exitOnComplete) EditorApplication.Exit(1);
            }
        }
    }
}
