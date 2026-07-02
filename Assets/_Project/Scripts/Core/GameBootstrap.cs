using StuntPig.Core.Events;
using StuntPig.Core.Scoring;
using StuntPig.Core.Sequencer;
using StuntPig.Core.StateMachine;
using StuntPig.Core.StateMachine.States;
using StuntPig.Core.Stunt;
using UnityEngine;

namespace StuntPig.Core.Core
{
    /// <summary>
    /// Scene entry point that wires core systems and starts the game state machine.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private LuckyEngineConfig _luckyEngineConfig;
        [SerializeField] private bool _autoInitializeOnStart = true;
        [SerializeField] private MonoBehaviour _gestureEvaluatorBehaviour;

        private GameContext _context;
        private IGestureEvaluator _gestureEvaluator;
        private System.Action<ForceLuckySaveRequestedEvent> _forceLuckyHandler;

        public GameContext Context => _context;

        public void SetAutoInitializeOnStart(bool value)
        {
            _autoInitializeOnStart = value;
        }

        private void Awake()
        {
            if (_gestureEvaluatorBehaviour != null)
            {
                _gestureEvaluator = _gestureEvaluatorBehaviour as IGestureEvaluator;
                if (_gestureEvaluator == null)
                {
                    Debug.LogWarning(
                        $"{nameof(GameBootstrap)}: Assigned gesture evaluator does not implement {nameof(IGestureEvaluator)}.");
                }
            }
        }

        private void Start()
        {
            if (_autoInitializeOnStart)
            {
                Initialize();
            }
        }

        private void Update()
        {
            if (_context == null)
            {
                return;
            }

            var deltaTime = Time.deltaTime;
            _context.StuntController.Tick(deltaTime);
            _context.RecoveryTimerService.Tick(deltaTime);
            _context.StateMachine.Tick(deltaTime);
        }

        private void OnDestroy()
        {
            Shutdown();
        }

        public void Initialize()
        {
            if (_context != null)
            {
                return;
            }

            if (_gameConfig == null)
            {
                _gameConfig = CreateRuntimeGameConfig();
                Debug.LogWarning($"{nameof(GameBootstrap)}: No GameConfig assigned. Using runtime defaults.");
            }

            _gameConfig.EnsureRuntimeDefaults();
            var eventBus = new EventBus();
            var stuntSession = new StuntSession();
            var scoreConfig = _gameConfig.ScoreConfig ?? CreateRuntimeScoreConfig();
            var chaosConfig = _gameConfig.ChaosConfig ?? CreateRuntimeChaosConfig();
            var chaosCalculator = new ChaosScoreCalculator(chaosConfig);
            var scoreCalculator = new ScoreCalculator(scoreConfig, chaosCalculator: chaosCalculator);
            var luckyConfig = _luckyEngineConfig != null
                ? _luckyEngineConfig
                : CreateRuntimeLuckyConfig();
            var luckyEngine = new LuckyEngine(luckyConfig);
            var stuntResolver = new StuntResolver(_gameConfig, luckyEngine, scoreCalculator);
            var scoreService = new ScoreService(eventBus);
            var chaosService = new ChaosService(eventBus);
            var recoveryTimerService = new RecoveryTimerService(eventBus, _gameConfig);
            var stuntController = new StuntController(stuntSession, _gestureEvaluator);
            StuntSequencerService stuntSequencerService = null;
            if (_gameConfig.EnableStuntSequencer)
            {
                stuntSequencerService = new StuntSequencerService(eventBus, stuntSession, luckyEngine);
                stuntSequencerService.RegisterDefinition(KickflipStuntDefinitionFactory.CreatePerformanceSlice());
            }

            var stateMachine = new GameStateMachine(eventBus);
            stateMachine.RegisterState(new IdleState());
            stateMachine.RegisterState(new ReadyState());
            stateMachine.RegisterState(new StuntActiveState());
            stateMachine.RegisterState(new ResolvingState());
            stateMachine.RegisterState(new ResultState());
            stateMachine.RegisterState(new RecoveringState());

            _context = new GameContext(
                _gameConfig,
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
                stuntSequencerService);

            stateMachine.Initialize(_context);
            stuntSequencerService?.Initialize(_context);
            stuntController.Initialize(_context);
            recoveryTimerService.Initialize();
            SubscribeDebugEvents(luckyEngine, eventBus);

            stateMachine.Start();
            eventBus.Publish(new GameInitializedEvent());
        }

        public void Shutdown()
        {
            if (_context == null)
            {
                return;
            }

            UnsubscribeDebugEvents(_context.LuckyEngine, _context.EventBus);
            _context.StuntSequencerService?.Shutdown();
            _context.StuntController.Shutdown();
            _context.RecoveryTimerService.Shutdown();
            _context.StateMachine.Shutdown();
            _context.EventBus.Clear();
            _context = null;
        }

        private void SubscribeDebugEvents(LuckyEngine luckyEngine, EventBus eventBus)
        {
            _forceLuckyHandler = _ =>
            {
                luckyEngine.ForceLucky = true;
            };
            eventBus.Subscribe(_forceLuckyHandler);
        }

        private void UnsubscribeDebugEvents(LuckyEngine luckyEngine, EventBus eventBus)
        {
            if (_forceLuckyHandler != null)
            {
                eventBus.Unsubscribe(_forceLuckyHandler);
                _forceLuckyHandler = null;
            }
        }

        private static GameConfig CreateRuntimeGameConfig()
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            return config;
        }

        private static ScoreConfig CreateRuntimeScoreConfig()
        {
            return ScriptableObject.CreateInstance<ScoreConfig>();
        }

        private static LuckyEngineConfig CreateRuntimeLuckyConfig()
        {
            return ScriptableObject.CreateInstance<LuckyEngineConfig>();
        }

        private static ChaosConfig CreateRuntimeChaosConfig()
        {
            return ScriptableObject.CreateInstance<ChaosConfig>();
        }
    }
}
