#if UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using StuntPig.Contracts.Motion;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Sequencer;
using StuntPig.Integrations;
using StuntPig.Integrations.Motion;
using UnityEngine;

namespace StuntPig.Tests.EditMode
{
    public sealed class ActMotionBridgeTests
    {
        private const string StuntId = "STUNT_KICKFLIP_01";

        [Test]
        public void ActStartedEvent_ConfiguresExpectedMotion()
        {
            using var harness = CreateHarness(enableSequencer: true);

            harness.EventBus.Publish(CreateActStarted(5, "pop", StuntMotionType.Pop, 1.2f));

            Assert.AreEqual(5, harness.Bridge.ActContext.ActIndex);
            Assert.AreEqual("pop", harness.Bridge.ActContext.ActId);
            Assert.AreEqual(StuntMotionType.Pop, harness.Bridge.ActContext.ExpectedMotion);
            Assert.IsTrue(harness.Provider.UsesActAwareDetection);
            Assert.AreEqual(StuntMotionType.Pop, harness.Provider.ActContext.ExpectedMotion);
        }

        [Test]
        public void PlaceholderActs_SuppressPlayerFacingHints()
        {
            using var harness = CreateHarness(enableSequencer: true);
            var feedback = new List<MotionFeedbackEvent>();
            var gestures = new List<GestureStartedEvent>();
            harness.EventBus.Subscribe<MotionFeedbackEvent>(evt => feedback.Add(evt));
            harness.EventBus.Subscribe<GestureStartedEvent>(evt => gestures.Add(evt));

            harness.EventBus.Publish(CreateActStarted(3, "placeholder", StuntMotionType.Placeholder, 0.5f));
            harness.Provider.SimulateGestureStarted(1f, StuntMotionType.Pop);

            Assert.IsTrue(harness.Bridge.Gate.SuppressesPlayerFeedback(harness.Bridge.ActContext));
            Assert.AreEqual(0, feedback.Count);
            Assert.AreEqual(0, gestures.Count);
        }

        [Test]
        public void ActFive_WrongMotion_IsRejected()
        {
            using var harness = CreateHarness(enableSequencer: true);
            var feedback = new List<MotionFeedbackEvent>();
            var gestures = new List<GestureStartedEvent>();
            harness.EventBus.Subscribe<MotionFeedbackEvent>(evt => feedback.Add(evt));
            harness.EventBus.Subscribe<GestureStartedEvent>(evt => gestures.Add(evt));

            harness.EventBus.Publish(CreateActStarted(5, "pop", StuntMotionType.Pop, 1.2f));
            harness.Provider.SimulateGestureStarted(1f, StuntMotionType.Hold);

            Assert.AreEqual(0, gestures.Count);
            Assert.AreEqual(1, feedback.Count);
            Assert.AreEqual(5, feedback[0].ActIndex);
            Assert.AreEqual(nameof(StuntMotionType.Pop), feedback[0].ExpectedMotion);
            Assert.AreEqual(nameof(StuntMotionType.Hold), feedback[0].DetectedMotion);
            Assert.IsFalse(string.IsNullOrEmpty(feedback[0].PlayerMessage));
        }

        [Test]
        public void ActFive_CorrectMotion_IsAccepted()
        {
            using var harness = CreateHarness(enableSequencer: true);
            var feedback = new List<MotionFeedbackEvent>();
            var gestures = new List<GestureStartedEvent>();
            harness.EventBus.Subscribe<MotionFeedbackEvent>(evt => feedback.Add(evt));
            harness.EventBus.Subscribe<GestureStartedEvent>(evt => gestures.Add(evt));

            harness.EventBus.Publish(CreateActStarted(5, "pop", StuntMotionType.Pop, 1.2f));
            harness.Provider.SimulateGestureStarted(1f, StuntMotionType.Pop);
            harness.Provider.SimulateGestureCompleted(1f, StuntMotionType.Pop);

            Assert.AreEqual(0, feedback.Count);
            Assert.AreEqual(1, gestures.Count);
        }

        [Test]
        public void LegacyFlow_WithoutSequencer_StillForwardsGestures()
        {
            using var harness = CreateHarness(enableSequencer: false);
            var gestures = new List<GestureStartedEvent>();
            var feedback = new List<MotionFeedbackEvent>();
            harness.EventBus.Subscribe<GestureStartedEvent>(evt => gestures.Add(evt));
            harness.EventBus.Subscribe<MotionFeedbackEvent>(evt => feedback.Add(evt));

            harness.Provider.SimulateGestureStarted(1f, StuntMotionType.Hold);

            Assert.AreEqual(1, gestures.Count);
            Assert.AreEqual(0, feedback.Count);
            Assert.IsTrue(harness.Provider.UsesLegacyDetection);
        }

        [Test]
        public void AgainRestart_ResetsMotionBridgeState()
        {
            using var harness = CreateHarness(enableSequencer: true);

            harness.EventBus.Publish(CreateActStarted(5, "pop", StuntMotionType.Pop, 1.2f));
            Assert.AreEqual(5, harness.Bridge.ActContext.ActIndex);
            Assert.AreEqual(StuntMotionType.Pop, harness.Bridge.ActContext.ExpectedMotion);

            harness.EventBus.Publish(new AgainRequestedEvent(StuntId));

            Assert.AreNotEqual(5, harness.Bridge.ActContext.ActIndex);
            Assert.AreEqual(0, harness.Bridge.ActContext.ActIndex);
            Assert.AreEqual(StuntMotionType.Hold, harness.Bridge.ActContext.ExpectedMotion);
            Assert.AreEqual(0, harness.Provider.ActContext.ActIndex);
        }

        private static ActStartedEvent CreateActStarted(
            int actIndex,
            string actId,
            StuntMotionType expectedMotion,
            float durationSeconds)
        {
            return new ActStartedEvent(
                StuntId,
                actIndex,
                actId,
                expectedMotion,
                animationCue: string.Empty,
                cameraCue: string.Empty,
                audioCue: string.Empty,
                durationSeconds);
        }

        private static TestHarness CreateHarness(bool enableSequencer)
        {
            return new TestHarness(enableSequencer);
        }

        private sealed class TestHarness : System.IDisposable
        {
            private readonly GameObject _root;

            public EventBus EventBus { get; }
            public ActMotionBridge Bridge { get; }
            public StubMotionInputProvider Provider { get; }

            public TestHarness(bool enableSequencer)
            {
                _root = new GameObject("ActMotionBridgeTestRoot");

                var config = ScriptableObject.CreateInstance<GameConfig>();
                config.EnsureRuntimeDefaults();
                SetPrivateField(config, "_enableStuntSequencer", enableSequencer);

                var bootstrap = _root.AddComponent<GameBootstrap>();
                SetPrivateField(bootstrap, "_gameConfig", config);
                SetPrivateField(bootstrap, "_autoInitializeOnStart", false);
                bootstrap.Initialize();

                EventBus = bootstrap.Context.EventBus;

                Provider = _root.AddComponent<StubMotionInputProvider>();
                Bridge = _root.AddComponent<ActMotionBridge>();

                var gameRoot = _root.AddComponent<GameRoot>();
                SetPrivateField(gameRoot, "gameBootstrap", bootstrap);
                SetPrivateField(gameRoot, "motionInputProviderBehaviour", Provider);
                SetPrivateField(Bridge, "gameRoot", gameRoot);

                Bridge.TrySubscribe();
                Provider.Enable();
            }

            public void Dispose()
            {
                Bridge.Unsubscribe();
                if (_root != null)
                {
                    Object.DestroyImmediate(_root);
                }
            }
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Missing private field '{fieldName}' on {target.GetType().Name}");
            field.SetValue(target, value);
        }
    }
}
#endif