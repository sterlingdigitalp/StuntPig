#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace StuntPig.Editor
{
    public static class StuntPigPlayModeSmokeRunner
    {
        private const string ScenePath = "Assets/_Project/Scenes/Prototype.unity";
        private const string TriggerPath = "Logs/run-smoke.trigger";

        [MenuItem("StuntPig/Run Play Mode Smoke Test")]
        public static void RunFromMenu()
        {
            RunSmokeTest();
        }

        public static void RunSmokeTest()
        {
            Directory.CreateDirectory("Logs");
            File.WriteAllText(TriggerPath, "run");
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }
    }
}
#endif