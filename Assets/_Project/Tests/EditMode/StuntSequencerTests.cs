#if UNITY_INCLUDE_TESTS
using System.Collections.Generic;
using NUnit.Framework;
using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Scoring;
using StuntPig.Core.Sequencer;
using StuntPig.Core.StateMachine;
using StuntPig.Core.StateMachine.States;
using StuntPig.Core.Stunt;

namespace StuntPig.Tests.EditMode
{
    public sealed class StuntSequencerTests
    {
        [Test]
        public void LegacyFlow_WithoutSequencer_StillResolvesOnSingleGesture()
        {
            var context = CreateContext(enableSequencer: false);

            context.EventBus.Publish(new StuntStartRequestedEvent("legacy"));
            context.EventBus.Publish(new GestureStartedEvent(1));
            context.EventBus.Publish(new GestureCompletedEvent(1, 1f));

            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
            Assert.AreEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
        }

        [Test]
        public void Sequencer_StartsActZero_OnRegisteredStuntStart()
        {
            var context = CreateContext(enableSequencer: true);
            var started = new List<ActStartedEvent>();
            context.EventBus.Subscribe<ActStartedEvent>(evt => started.Add(evt));

            context.EventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));

            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);
            Assert.AreEqual(1, started.Count);
            Assert.AreEqual(0, started[0].ActIndex);
            Assert.AreEqual("commit", started[0].ActId);
        }

        [Test]
        public void Sequencer_DefersGestureResolutionUntilStuntCompletes()
        {
            var context = CreateContext(enableSequencer: true);

            context.EventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));
            context.EventBus.Publish(new GestureStartedEvent(1));
            context.EventBus.Publish(new GestureCompletedEvent(1, 1f));

            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);
            Assert.IsTrue(context.StuntSequencerService.IsActive);
        }

        [Test]
        public void Sequencer_MagicSixSlice_CompletesPerformanceAndResolves()
        {
            var context = CreateContext(enableSequencer: true, useTestDurations: true);
            var actCompleted = new List<ActCompletedEvent>();
            var stuntCompleted = new List<StuntCompletedEvent>();
            context.EventBus.Subscribe<ActCompletedEvent>(evt => actCompleted.Add(evt));
            context.EventBus.Subscribe<StuntCompletedEvent>(evt => stuntCompleted.Add(evt));

            context.EventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));

            AdvanceThroughPerformanceSlice(context);

            Assert.AreEqual(1, stuntCompleted.Count);
            Assert.GreaterOrEqual(actCompleted.Count, 6);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
            Assert.IsTrue(context.StuntSession.GestureCompleted);
            Assert.AreEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
        }

        [Test]
        public void AgainRequested_PublishesEquivalentStuntStart()
        {
            var context = CreateContext(enableSequencer: true);
            var starts = 0;
            context.EventBus.Subscribe<StuntStartRequestedEvent>(_ => starts++);

            context.EventBus.Publish(new AgainRequestedEvent(KickflipStuntDefinitionFactory.StuntId));

            Assert.AreEqual(1, starts);
        }

        [Test]
        public void AgainRequested_FromResult_RestartsPerformanceSlice()
        {
            var context = CreateContext(enableSequencer: true, useTestDurations: true);
            var restarted = new List<StuntRestartedEvent>();
            context.EventBus.Subscribe<StuntRestartedEvent>(evt => restarted.Add(evt));

            context.EventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));
            AdvanceThroughPerformanceSlice(context);

            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
            var restartedBeforeAgain = restarted.Count;

            context.EventBus.Publish(new AgainRequestedEvent(KickflipStuntDefinitionFactory.StuntId));

            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);
            Assert.AreEqual(0, context.StuntSequencerService.Sequencer.CurrentActIndex);
            Assert.AreEqual(restartedBeforeAgain + 1, restarted.Count);
        }

        [Test]
        public void Sequencer_FailedStunt_TransitionsToResolving()
        {
            var context = CreateContext(enableSequencer: true, useTestDurations: true);
            context.LuckyEngine.BaseChance = 0f;
            var failed = new List<StuntFailedEvent>();
            context.EventBus.Subscribe<StuntFailedEvent>(evt => failed.Add(evt));

            context.EventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));

            CompleteGestureAct(context, 0);
            CompleteGestureAct(context, 1);
            TickThroughPlaceholders(context, 2, 4);
            TickUntilAct(context, 5);
            context.EventBus.Publish(new GestureStartedEvent(6));
            context.EventBus.Publish(new GestureFailedEvent(6, "weak pop"));

            Assert.AreEqual(1, failed.Count);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
            Assert.AreEqual(StuntOutcome.Fail, context.StuntSession.ResolvedOutcome);
        }

        private static void AdvanceThroughPerformanceSlice(GameContext context)
        {
            CompleteGestureAct(context, 0);
            CompleteGestureAct(context, 1);
            TickThroughPlaceholders(context, 2, 4);
            CompleteGestureAct(context, 5);
            CompleteGestureAct(context, 6);
            TickThroughPlaceholders(context, 7, 8);
            CompleteGestureAct(context, 9);
            TickCelebrate(context, 10);
        }

        private static void CompleteGestureAct(GameContext context, int expectedActIndex)
        {
            TickUntilAct(context, expectedActIndex);
            var gestureId = expectedActIndex + 1;
            context.EventBus.Publish(new GestureStartedEvent(gestureId));
            context.EventBus.Publish(new GestureCompletedEvent(gestureId, 1f));
            TickTransitions(context);
        }

        private static void TickThroughPlaceholders(GameContext context, int fromAct, int toAct)
        {
            for (var act = fromAct; act <= toAct; act++)
            {
                TickUntilAct(context, act);
                AdvanceCurrentAct(context);
            }
        }

        private static void TickCelebrate(GameContext context, int actIndex)
        {
            TickUntilAct(context, actIndex);
            for (var i = 0; i < 50; i++)
            {
                context.StateMachine.Tick(0.02f);
                context.StuntSequencerService.Tick(0.02f);

                if (context.StuntSequencerService.Sequencer.Phase == StuntSequencerPhase.Completed
                    || context.StateMachine.CurrentStateType == GameStateType.Resolving)
                {
                    return;
                }
            }
        }

        private static void AdvanceCurrentAct(GameContext context)
        {
            var startAct = context.StuntSequencerService.Sequencer.CurrentActIndex;
            for (var i = 0; i < 50; i++)
            {
                context.StateMachine.Tick(0.02f);
                context.StuntSequencerService.Tick(0.02f);

                if (context.StuntSequencerService.Sequencer.CurrentActIndex > startAct
                    && context.StuntSequencerService.Sequencer.Phase == StuntSequencerPhase.Running)
                {
                    return;
                }
            }
        }

        private static void TickUntilAct(GameContext context, int actIndex)
        {
            for (var i = 0; i < 200; i++)
            {
                if (context.StuntSequencerService.Sequencer.CurrentActIndex == actIndex)
                {
                    return;
                }

                context.StateMachine.Tick(0.05f);
                context.StuntSequencerService.Tick(0.05f);
            }

            Assert.AreEqual(actIndex, context.StuntSequencerService.Sequencer.CurrentActIndex);
        }

        private static void TickTransitions(GameContext context)
        {
            var startAct = context.StuntSequencerService.Sequencer.CurrentActIndex;
            for (var i = 0; i < 50; i++)
            {
                context.StateMachine.Tick(0.02f);
                context.StuntSequencerService.Tick(0.02f);

                if (context.StuntSequencerService.Sequencer.CurrentActIndex > startAct
                    && context.StuntSequencerService.Sequencer.Phase == StuntSequencerPhase.Running)
                {
                    return;
                }

                if (context.StuntSequencerService.Sequencer.Phase == StuntSequencerPhase.Completed)
                {
                    return;
                }
            }
        }

        private static GameContext CreateContext(bool enableSequencer, bool useTestDurations = false)
        {
            var config = UnityEngine.ScriptableObject.CreateInstance<GameConfig>();
            config.EnsureRuntimeDefaults();
            var configType = typeof(GameConfig);
            if (enableSequencer)
            {
                var enableField = configType.GetField(
                    "_enableStuntSequencer",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                enableField?.SetValue(config, true);
            }

            if (useTestDurations)
            {
                var resultDurationField = configType.GetField(
                    "_resultDisplayDuration",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                resultDurationField?.SetValue(config, 30f);
            }

            var eventBus = new EventBus();
            var stuntSession = new StuntSession();
            var scoreCalculator = new ScoreCalculator(UnityEngine.ScriptableObject.CreateInstance<ScoreConfig>());
            var luckyEngine = new LuckyEngine(UnityEngine.ScriptableObject.CreateInstance<LuckyEngineConfig>());
            var stuntResolver = new StuntResolver(config, luckyEngine, scoreCalculator);
            var scoreService = new ScoreService(eventBus);
            var chaosService = new ChaosService(eventBus);
            var recoveryTimerService = new RecoveryTimerService(eventBus, config);
            var stuntController = new StuntController(stuntSession, null);

            StuntSequencerService sequencerService = null;
            if (enableSequencer)
            {
                sequencerService = new StuntSequencerService(eventBus, stuntSession, luckyEngine);
                var definition = useTestDurations
                    ? KickflipStuntDefinitionFactory.CreateTestSlice()
                    : KickflipStuntDefinitionFactory.CreatePerformanceSlice();
                sequencerService.RegisterDefinition(definition);
            }

            var stateMachine = new GameStateMachine(eventBus);
            stateMachine.RegisterState(new IdleState());
            stateMachine.RegisterState(new ReadyState());
            stateMachine.RegisterState(new StuntActiveState());
            stateMachine.RegisterState(new ResolvingState());
            stateMachine.RegisterState(new ResultState());
            stateMachine.RegisterState(new RecoveringState());

            var context = new GameContext(
                config,
                eventBus,
                stateMachine,
                scoreService,
                chaosService,
                scoreCalculator,
                recoveryTimerService,
                luckyEngine,
                stuntSession,
                stuntController,
                stuntResolver,
                sequencerService);

            stateMachine.Initialize(context);
            sequencerService?.Initialize(context);
            stuntController.Initialize(context);
            recoveryTimerService.Initialize();
            stateMachine.Start();
            eventBus.Publish(new GameInitializedEvent());
            return context;
        }
    }
}
#endif