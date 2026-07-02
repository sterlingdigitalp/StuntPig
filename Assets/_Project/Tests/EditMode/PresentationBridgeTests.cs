#if UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using StuntPig.Core.Events;
using StuntPig.Core.Sequencer;
using StuntPig.Core.Stunt;
using StuntPig.Integrations.Performance;
using UnityEngine;

namespace StuntPig.Tests.EditMode
{
    public sealed class PresentationBridgeTests
    {
        private readonly List<GameObject> createdObjects = new();

        [TearDown]
        public void TearDown()
        {
            for (var i = createdObjects.Count - 1; i >= 0; i--)
            {
                if (createdObjects[i] != null)
                {
                    Object.DestroyImmediate(createdObjects[i]);
                }
            }

            createdObjects.Clear();
        }

        [Test]
        public void PerformanceConductor_PlaceholderActStarted_RoutesCameraOnly()
        {
            var bus = new EventBus();
            var director = CreateCameraDirector(out _);
            director.OnActStarted(0, "S_HERO_M");
            Assert.AreEqual("S_HERO_M", director.CurrentShotId);

            var conductor = CreateGameObject("Conductor").AddComponent<PerformanceConductor>();
            conductor.Initialize(bus, null, null, director);

            bus.Publish(new ActStartedEvent(
                KickflipStuntDefinitionFactory.StuntId,
                2,
                "balance_placeholder",
                StuntMotionType.Level,
                string.Empty,
                "S_SIDE_M",
                string.Empty,
                0.1f));

            Assert.AreEqual("S_SIDE_M", director.CurrentShotId);
        }

        [Test]
        public void CameraDirector_SetEventBus_BindsLuckySignatureAfterBootstrap()
        {
            var bus = new EventBus();
            var director = CreateCameraDirector(out _);

            director.SetEventBus(bus);
            bus.Publish(new LuckySignatureTriggeredEvent(9));

            Assert.IsTrue(director.IsLuckySignatureActive);
            Assert.AreEqual("S_LUCKY_SIGNATURE", director.CurrentShotId);
        }

        [Test]
        public void CameraDirector_SetEventBus_BindsSequencerLuckySignature()
        {
            var bus = new EventBus();
            var director = CreateCameraDirector(out _);

            director.SetEventBus(bus);
            bus.Publish(new SequencerLuckyTriggeredEvent(
                KickflipStuntDefinitionFactory.StuntId,
                9,
                "land",
                "near miss"));

            Assert.IsTrue(director.IsLuckySignatureActive);
            Assert.AreEqual("S_LUCKY_SIGNATURE", director.CurrentShotId);
        }

        [Test]
        public void CameraDirector_ActNineStartsImpactShake()
        {
            var director = CreateCameraDirector(out _);

            director.OnActStarted(9, "S_IMPACT_L");

            Assert.IsFalse(director.IsShaking);
            Assert.AreEqual("S_IMPACT_L", director.CurrentShotId);
        }

        [Test]
        public void CameraDirector_NonCutBlendStartsFromCurrentCameraPosition()
        {
            var director = CreateCameraDirector(out var camera);
            var startPosition = new Vector3(10f, 2f, -5f);
            camera.transform.position = startPosition;

            director.OnActStarted(1, "S_TRACK_L");

            Assert.IsTrue(director.IsBlending);
            Assert.Less(Vector3.Distance(startPosition, director.BlendStartPosition), 0.001f);
        }

        [Test]
        public void PerformanceConductor_StuntCompleted_PublishesAgainButtonReady()
        {
            var bus = new EventBus();
            var conductor = CreateGameObject("Conductor").AddComponent<PerformanceConductor>();
            var readyEvents = new List<AgainButtonReadyEvent>();
            bus.Subscribe<AgainButtonReadyEvent>(evt => readyEvents.Add(evt));
            conductor.Initialize(bus, null, null, null);

            bus.Publish(new StuntCompletedEvent(
                KickflipStuntDefinitionFactory.StuntId,
                8f,
                6,
                800,
                1f));

            Assert.AreEqual(1, readyEvents.Count);
            Assert.AreEqual(1.0f, readyEvents[0].DelaySeconds);
        }

        [Test]
        public void PerformanceConductor_StuntFailed_PublishesAgainButtonReady()
        {
            var bus = new EventBus();
            var conductor = CreateGameObject("Conductor").AddComponent<PerformanceConductor>();
            var readyEvents = new List<AgainButtonReadyEvent>();
            bus.Subscribe<AgainButtonReadyEvent>(evt => readyEvents.Add(evt));
            conductor.Initialize(bus, null, null, null);

            bus.Publish(new StuntFailedEvent(
                KickflipStuntDefinitionFactory.StuntId,
                9,
                "land",
                "missed impact",
                7f));

            Assert.AreEqual(1, readyEvents.Count);
            Assert.AreEqual(0.75f, readyEvents[0].DelaySeconds);
        }

        [Test]
        public void StuntSequencer_RunningAct_PublishesActProgress()
        {
            var bus = new EventBus();
            var session = new StuntSession();
            var sequencer = new StuntSequencer(bus, session);
            var progressEvents = new List<ActProgressEvent>();
            bus.Subscribe<ActProgressEvent>(evt => progressEvents.Add(evt));
            sequencer.SetDefinition(KickflipStuntDefinitionFactory.CreateTestSlice());

            Assert.IsTrue(sequencer.TryStart(KickflipStuntDefinitionFactory.StuntId));
            sequencer.Tick(0.1f);

            Assert.Greater(progressEvents.Count, 0);
            Assert.AreEqual(0, progressEvents[0].ActIndex);
            Assert.Greater(progressEvents[0].Progress01, 0f);
        }

        private CameraDirector CreateCameraDirector(out Camera camera)
        {
            var cameraObject = CreateGameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            camera.transform.position = new Vector3(0f, 1.2f, -4f);
            camera.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
            camera.fieldOfView = 42f;

            var targetObject = CreateGameObject("PigTarget");
            targetObject.transform.position = Vector3.zero;

            var director = CreateGameObject("CameraDirector").AddComponent<CameraDirector>();
            SetPrivateField(director, "targetCamera", camera);
            SetPrivateField(director, "defaultTarget", targetObject.transform);
            SetPrivateField(director, "defaultPosition", camera.transform.position);
            SetPrivateField(director, "defaultRotation", camera.transform.rotation);
            SetPrivateField(director, "defaultFov", camera.fieldOfView);
            InvokeDirectorInitialized(director);
            return director;
        }

        private static void InvokeDirectorInitialized(CameraDirector director)
        {
            var buildLibrary = typeof(CameraDirector).GetMethod(
                "BuildShotLibrary",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(buildLibrary);
            buildLibrary.Invoke(director, null);
        }

        private GameObject CreateGameObject(string name)
        {
            var go = new GameObject(name);
            createdObjects.Add(go);
            return go;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Missing field {fieldName}");
            field.SetValue(target, value);
        }
    }
}
#endif
