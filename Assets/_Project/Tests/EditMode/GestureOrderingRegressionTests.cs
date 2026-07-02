#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Scoring;
using StuntPig.Core.StateMachine;
using StuntPig.Core.StateMachine.States;
using StuntPig.Core.Stunt;

namespace StuntPig.Tests.EditMode
{
    /// <summary>
    /// Regression tests for EventBus LIFO ordering: StuntController must record gesture
    /// results before the state machine transitions to Resolving.
    /// </summary>
    public sealed class GestureOrderingRegressionTests
    {
        private const float SuccessAccuracy = 1f;

        [Test]
        public void HighConfidenceCompletedGesture_ResolvesAsSuccess()
        {
            var context = CreateContext();
            StartStuntWithGesture(context, gestureId: 1);

            context.EventBus.Publish(new GestureCompletedEvent(1, SuccessAccuracy));

            Assert.IsTrue(context.StuntSession.GestureCompleted);
            Assert.IsFalse(context.StuntSession.GestureFailed);
            Assert.AreEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
        }

        [Test]
        public void GestureFailure_ResolvesAsFail()
        {
            var context = CreateContext();
            context.LuckyEngine.ForceLucky = false;
            context.LuckyEngine.BaseChance = 0f;
            StartStuntWithGesture(context, gestureId: 2);

            context.EventBus.Publish(new GestureFailedEvent(2, "test fail"));

            Assert.IsTrue(context.StuntSession.GestureFailed);
            Assert.IsFalse(context.StuntSession.GestureCompleted);
            Assert.AreEqual(StuntOutcome.Fail, context.StuntSession.ResolvedOutcome);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
        }

        [Test]
        public void ForcedLuckyPath_ResolvesAsLuckySave()
        {
            var context = CreateContext();
            context.LuckyEngine.ForceLucky = true;
            StartStuntWithGesture(context, gestureId: 3);

            context.EventBus.Publish(new GestureFailedEvent(3, "forced lucky path"));

            Assert.IsTrue(context.StuntSession.GestureFailed);
            Assert.AreEqual(StuntOutcome.LuckySave, context.StuntSession.ResolvedOutcome);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);
        }

        [Test]
        public void WrongInitOrder_WouldFailRegression()
        {
            var context = CreateContextWithWrongInitOrder();
            StartStuntWithGesture(context, gestureId: 4);

            context.EventBus.Publish(new GestureCompletedEvent(4, SuccessAccuracy));

            Assert.IsFalse(context.StuntSession.GestureCompleted);
            Assert.AreNotEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
        }

        private static void StartStuntWithGesture(GameContext context, int gestureId)
        {
            context.EventBus.Publish(new StuntStartRequestedEvent("regression"));
            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);
            context.EventBus.Publish(new GestureStartedEvent(gestureId));
            Assert.AreEqual(gestureId, context.StuntSession.ActiveGestureId);
        }

        private static GameContext CreateContext()
        {
            return CreateContext(stateMachineInitializesFirst: true);
        }

        private static GameContext CreateContextWithWrongInitOrder()
        {
            return CreateContext(stateMachineInitializesFirst: false);
        }

        private static GameContext CreateContext(bool stateMachineInitializesFirst)
        {
            var config = UnityEngine.ScriptableObject.CreateInstance<GameConfig>();
            config.EnsureRuntimeDefaults();
            var eventBus = new EventBus();
            var stuntSession = new StuntSession();
            var scoreCalculator = new ScoreCalculator(UnityEngine.ScriptableObject.CreateInstance<ScoreConfig>());
            var luckyEngine = new LuckyEngine(UnityEngine.ScriptableObject.CreateInstance<LuckyEngineConfig>());
            var stuntResolver = new StuntResolver(config, luckyEngine, scoreCalculator);
            var scoreService = new ScoreService(eventBus);
            var chaosService = new ChaosService(eventBus);
            var recoveryTimerService = new RecoveryTimerService(eventBus, config);
            var stuntController = new StuntController(stuntSession, null);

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
                stuntResolver);

            if (stateMachineInitializesFirst)
            {
                stateMachine.Initialize(context);
                stuntController.Initialize(context);
            }
            else
            {
                stuntController.Initialize(context);
                stateMachine.Initialize(context);
            }

            recoveryTimerService.Initialize();
            stateMachine.Start();
            eventBus.Publish(new GameInitializedEvent());
            return context;
        }
    }
}
#endif