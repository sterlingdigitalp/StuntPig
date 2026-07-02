using StuntPig.Core.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Stunt;

namespace StuntPig.Core.StateMachine.States
{
    public sealed class ResultState : IGameState
    {
        private float _displayTimer;
        private bool _hasPublishedResultShown;

        public GameStateType StateType => GameStateType.Result;

        public void Enter(GameContext context)
        {
            _displayTimer = 0f;
            _hasPublishedResultShown = false;

            var outcome = context.StuntSession.ResolvedOutcome
                ?? StuntOutcome.Fail;

            context.EventBus.Publish(new ResultShownEvent(outcome));
            _hasPublishedResultShown = true;

            var displayDuration = context.Config?.ResultDisplayDuration ?? 0f;
            if (displayDuration <= 0f)
            {
                context.StateMachine.RequestTransition(GameStateType.Recovering);
            }
        }

        public void Exit(GameContext context)
        {
        }

        public void Tick(GameContext context, float deltaTime)
        {
            if (!_hasPublishedResultShown)
            {
                return;
            }

            var displayDuration = context.Config?.ResultDisplayDuration ?? 0f;
            if (displayDuration <= 0f)
            {
                return;
            }

            _displayTimer += deltaTime;
            if (_displayTimer >= displayDuration)
            {
                context.StateMachine.RequestTransition(GameStateType.Recovering);
            }
        }
    }
}