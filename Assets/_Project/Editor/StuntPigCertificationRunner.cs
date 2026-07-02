#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace StuntPig.Editor
{
    [InitializeOnLoad]
    public static class StuntPigCertificationRunner
    {
        private const string TriggerPath = "Logs/run-certification.trigger";
        private const string StatusPath = "Logs/certification-status.txt";

        static StuntPigCertificationRunner()
        {
            EditorApplication.delayCall += TryRunCertificationFromTrigger;
        }

        [MenuItem("StuntPig/Run Edit Mode Certification")]
        public static void RunFromMenu()
        {
            RunEditModeTests();
        }

        private static void TryRunCertificationFromTrigger()
        {
            if (!File.Exists(TriggerPath))
            {
                return;
            }

            try
            {
                File.Delete(TriggerPath);
            }
            catch (IOException)
            {
                return;
            }

            RunEditModeTests();
        }

        private static void RunEditModeTests()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var filter = new Filter
            {
                testMode = TestMode.EditMode,
                assemblyNames = new[] { "StuntPig.Tests" }
            };

            var fullStatusPath = Path.GetFullPath(StatusPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullStatusPath) ?? "Logs");

            var completion = new EditModeTestCompletion(fullStatusPath);
            api.RegisterCallbacks(completion);
            api.Execute(new ExecutionSettings(filter));

            UnityEngine.Debug.Log($"{nameof(StuntPigCertificationRunner)}: Edit Mode test run started.");
        }

        private sealed class EditModeTestCompletion : ICallbacks
        {
            private readonly string _statusPath;

            public EditModeTestCompletion(string statusPath)
            {
                _statusPath = statusPath;
            }

            public void RunStarted(ITestAdaptor testsToRun)
            {
                File.WriteAllText(_statusPath, $"RUNNING {DateTime.UtcNow:O}\n");
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                var builder = new StringBuilder();
                builder.AppendLine($"FINISHED {DateTime.UtcNow:O}");
                builder.AppendLine($"PASS={result.PassCount} FAIL={result.FailCount} SKIP={result.SkipCount} INCONCLUSIVE={result.InconclusiveCount}");
                builder.AppendLine($"RESULT={result.TestStatus}");
                AppendFailures(result, builder, 0);
                File.WriteAllText(_statusPath, builder.ToString());
                UnityEngine.Debug.Log($"{nameof(StuntPigCertificationRunner)}: {builder.ToString().Replace('\n', ' ')}");
            }

            public void TestStarted(ITestAdaptor test) { }

            public void TestFinished(ITestResultAdaptor result)
            {
                if (result.TestStatus == TestStatus.Failed)
                {
                    UnityEngine.Debug.LogError($"{result.Test.Name}: {result.Message}\n{result.StackTrace}");
                }
            }

            private static void AppendFailures(ITestResultAdaptor result, StringBuilder builder, int depth)
            {
                if (result.HasChildren)
                {
                    foreach (var child in result.Children)
                    {
                        AppendFailures(child, builder, depth + 1);
                    }

                    return;
                }

                if (result.TestStatus == TestStatus.Failed)
                {
                    builder.AppendLine($"FAIL: {result.Test.Name} — {result.Message}");
                }
            }
        }
    }
}
#endif