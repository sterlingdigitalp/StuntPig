#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using StuntPig.Contracts.Animation;
using StuntPig.Integrations.Animation;
using UnityEngine;

namespace StuntPig.Tests.EditMode
{
    public sealed class PigAnimationControllerTests
    {
        [Test]
        public void PlayReady_EntersReadyPhase()
        {
            var controller = CreateController();
            controller.PlayReady();
            Assert.AreEqual(PigAnimationPhase.Ready, controller.CurrentPhase);
            Object.DestroyImmediate(controller.gameObject);
        }

        [Test]
        public void PlaySuccess_EntersSuccessPhase()
        {
            var controller = CreateController();
            controller.PlaySuccess();
            Assert.AreEqual(PigAnimationPhase.Success, controller.CurrentPhase);
            Object.DestroyImmediate(controller.gameObject);
        }

        [Test]
        public void GestureUpdateDuringStuntLoop_AcceptsProgress()
        {
            var controller = CreateController();
            controller.PlayStuntLoop();
            controller.OnGestureUpdated(1, 0.75f);
            controller.OnGestureCompleted(1, 1f);
            Assert.AreEqual(PigAnimationPhase.StuntLoop, controller.CurrentPhase);
            Object.DestroyImmediate(controller.gameObject);
        }

        private static PigAnimationController CreateController()
        {
            var gameObject = new GameObject("PigAnimationTest");
            return gameObject.AddComponent<PigAnimationController>();
        }
    }
}
#endif