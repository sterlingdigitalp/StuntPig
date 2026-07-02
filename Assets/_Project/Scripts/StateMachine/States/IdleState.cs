using StuntPig.Core.Core;

namespace StuntPig.Core.StateMachine.States
{
    public sealed class IdleState : IGameState
    {
        public GameStateType StateType => GameStateType.Idle;

        public void Enter(GameContext context)
        {
            context.StuntSession.Reset();
            context.RecoveryTimerService.Stop();
        }

        public void Exit(GameContext context)
        {
        }

        public void Tick(GameContext context, float deltaTime)
        {
        }
    }
}