#if UNITY_EDITOR
using System;
using System.IO;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Debug
{
    public sealed class PlayModeSmokeDriver : MonoBehaviour
    {
        private const string StatusPath = "Logs/smoke-test-status.txt";
        private const string TriggerPath = "Logs/run-smoke.trigger";
        private const float TimeoutSeconds = 12f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void TryAutoStartFromTrigger()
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

            CreateForRun();
        }

        private GameBootstrap bootstrap;
        private float elapsed;
        private int step;

        public static void CreateForRun()
        {
            if (UnityEngine.Object.FindAnyObjectByType<PlayModeSmokeDriver>() != null)
            {
                return;
            }

            var driverObject = new GameObject(nameof(PlayModeSmokeDriver));
            driverObject.AddComponent<PlayModeSmokeDriver>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            if (elapsed > TimeoutSeconds)
            {
                Finish(false, "Smoke test timed out.");
                return;
            }

            bootstrap ??= UnityEngine.Object.FindAnyObjectByType<GameBootstrap>();
            var context = bootstrap != null ? bootstrap.Context : null;
            if (context == null)
            {
                return;
            }

            context.StuntController.Tick(Time.deltaTime);
            context.RecoveryTimerService.Tick(Time.deltaTime);
            context.StateMachine.Tick(Time.deltaTime);

            switch (step)
            {
                case 0:
                    if (context.StateMachine.CurrentStateType != GameStateType.Ready)
                    {
                        return;
                    }

                    context.EventBus.Publish(new StuntStartRequestedEvent("smoke"));
                    step = 1;
                    return;
                case 1:
                    if (context.StateMachine.CurrentStateType != GameStateType.StuntActive)
                    {
                        return;
                    }

                    context.EventBus.Publish(new GestureStartedEvent(1));
                    context.EventBus.Publish(new GestureCompletedEvent(1, 1f));
                    step = 2;
                    return;
                case 2:
                    if (!context.StuntSession.GestureCompleted ||
                        context.StuntSession.ResolvedOutcome != StuntOutcome.Success)
                    {
                        if (context.StateMachine.CurrentStateType == GameStateType.Result ||
                            context.StateMachine.CurrentStateType == GameStateType.Recovering)
                        {
                            Finish(false, "Gesture did not resolve as Success.");
                        }

                        return;
                    }

                    step = 3;
                    return;
                default:
                    if (context.StateMachine.CurrentStateType != GameStateType.Ready)
                    {
                        return;
                    }

                    if (context.ScoreService.Score <= 0)
                    {
                        Finish(false, "Score did not increase after success stunt.");
                        return;
                    }

                    Finish(true, "Smoke test passed.");
                    break;
            }
        }

        private static void Finish(bool passed, string message)
        {
            var status =
                $"FINISHED {DateTime.UtcNow:O}\n" +
                $"RESULT={(passed ? "Passed" : "Failed")}\n" +
                $"{message}\n";
            File.WriteAllText(Path.GetFullPath(StatusPath), status);
            UnityEngine.Debug.Log($"{nameof(PlayModeSmokeDriver)}: {message}");

            var driver = UnityEngine.Object.FindAnyObjectByType<PlayModeSmokeDriver>();
            if (driver != null)
            {
                Destroy(driver.gameObject);
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
#endif