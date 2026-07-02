using StuntPig.Core.Core;

namespace StuntPig.Core.StateMachine.States
{
    public sealed class RecoveringState : IGameState
    {
        public GameStateType StateType => GameStateType.Recovering;

        public void Enter(GameContext context)
        {
            context.RecoveryTimerService.Start();
        }

        public void Exit(GameContext context)
        {
            context.RecoveryTimerService.Stop();
        }

        public void Tick(GameContext context, float deltaTime)
        {
        }
    }
}