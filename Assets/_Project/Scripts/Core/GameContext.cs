using StuntPig.Core.Events;
using StuntPig.Core.Scoring;
using StuntPig.Core.Sequencer;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.Core
{
    /// <summary>
    /// Central service locator and runtime context for core game systems.
    /// </summary>
    public sealed class GameContext
    {
        public GameConfig Config { get; }
        public EventBus EventBus { get; }
        public GameStateMachine StateMachine { get; }
        public ScoreService ScoreService { get; }
        public ChaosService ChaosService { get; }
        public ScoreCalculator ScoreCalculator { get; }
        public RecoveryTimerService RecoveryTimerService { get; }
        public LuckyEngine LuckyEngine { get; }
        public StuntSession StuntSession { get; }
        public StuntController StuntController { get; }
        public StuntResolver StuntResolver { get; }
        public StuntSequencerService StuntSequencerService { get; }

        public GameContext(
            GameConfig config,
            EventBus eventBus,
            GameStateMachine stateMachine,
            ScoreService scoreService,
            ChaosService chaosService,
            ScoreCalculator scoreCalculator,
            RecoveryTimerService recoveryTimerService,
            LuckyEngine luckyEngine,
            StuntSession stuntSession,
            StuntController stuntController,
            StuntResolver stuntResolver,
            StuntSequencerService stuntSequencerService = null)
        {
            Config = config;
            EventBus = eventBus;
            StateMachine = stateMachine;
            ScoreService = scoreService;
            ChaosService = chaosService;
            ScoreCalculator = scoreCalculator;
            RecoveryTimerService = recoveryTimerService;
            LuckyEngine = luckyEngine;
            StuntSession = stuntSession;
            StuntController = stuntController;
            StuntResolver = stuntResolver;
            StuntSequencerService = stuntSequencerService;
        }
    }
}
