#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace StuntPig.Tests.PlayMode
{
    public sealed class PrototypeSmokeTests
    {
        private const float StepTimeoutSeconds = 10f;

        [UnityTest]
        public IEnumerator PrototypeScene_ReachesReadyAndCompletesSuccessStunt()
        {
            yield return SceneManager.LoadSceneAsync("Prototype");

            var bootstrap = Object.FindAnyObjectByType<GameBootstrap>();
            Assert.IsNotNull(bootstrap, "GameBootstrap was not created by PrototypeWiring.");

            yield return WaitUntil(() => bootstrap.Context != null, StepTimeoutSeconds);
            var context = bootstrap.Context;
            Assert.IsNotNull(context.EventBus);
            Assert.AreEqual(GameStateType.Ready, context.StateMachine.CurrentStateType);

            context.EventBus.Publish(new StuntStartRequestedEvent("smoke"));
            yield return null;
            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);

            context.EventBus.Publish(new GestureStartedEvent(1));
            context.EventBus.Publish(new GestureCompletedEvent(1, 1f));
            yield return null;

            Assert.IsTrue(context.StuntSession.GestureCompleted);
            Assert.AreEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);

            var elapsed = 0f;
            while (context.StateMachine.CurrentStateType != GameStateType.Ready && elapsed < StepTimeoutSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(GameStateType.Ready, context.StateMachine.CurrentStateType);
            Assert.Greater(context.ScoreService.Score, 0);
        }

        private static IEnumerator WaitUntil(System.Func<bool> predicate, float timeoutSeconds)
        {
            var elapsed = 0f;
            while (!predicate() && elapsed < timeoutSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(predicate(), "Timed out waiting for play mode bootstrap.");
        }
    }
}
#endif