using StuntPig.Core.Core;

namespace StuntPig.Core.StateMachine.States
{
    public sealed class StuntActiveState : IGameState
    {
        public GameStateType StateType => GameStateType.StuntActive;

        public void Enter(GameContext context)
        {
        }

        public void Exit(GameContext context)
        {
            context.StuntSession.End();
        }

        public void Tick(GameContext context, float deltaTime)
        {
            context.StuntSequencerService?.Tick(deltaTime);
        }
    }
}