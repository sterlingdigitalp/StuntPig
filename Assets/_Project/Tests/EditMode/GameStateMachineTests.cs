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
    public sealed class GameStateMachineTests
    {
        [Test]
        public void InitializedGameTransitionsToReady()
        {
            var context = CreateContext();
            Assert.AreEqual(GameStateType.Ready, context.StateMachine.CurrentStateType);
        }

        [Test]
        public void StuntLoopAdvancesThroughRecovery()
        {
            var context = CreateContext();

            context.EventBus.Publish(new StuntStartRequestedEvent("test"));
            Assert.AreEqual(GameStateType.StuntActive, context.StateMachine.CurrentStateType);

            context.EventBus.Publish(new GestureStartedEvent(1));
            context.EventBus.Publish(new GestureCompletedEvent(1, 1f));
            Assert.IsTrue(context.StuntSession.GestureCompleted);
            Assert.AreEqual(StuntOutcome.Success, context.StuntSession.ResolvedOutcome);
            Assert.AreEqual(GameStateType.Result, context.StateMachine.CurrentStateType);

            context.StateMachine.Tick(2f);
            Assert.AreEqual(GameStateType.Recovering, context.StateMachine.CurrentStateType);

            context.RecoveryTimerService.Tick(10f);
            Assert.AreEqual(GameStateType.Ready, context.StateMachine.CurrentStateType);
        }

        private static GameContext CreateContext()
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

            stateMachine.Initialize(context);
            stuntController.Initialize(context);
            recoveryTimerService.Initialize();
            stateMachine.Start();
            eventBus.Publish(new GameInitializedEvent());
            return context;
        }
    }
}
#endif
