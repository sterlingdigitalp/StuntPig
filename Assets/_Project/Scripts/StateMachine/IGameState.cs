using StuntPig.Core.Core;

namespace StuntPig.Core.StateMachine
{
    public interface IGameState
    {
        GameStateType StateType { get; }

        void Enter(GameContext context);
        void Exit(GameContext context);
        void Tick(GameContext context, float deltaTime);
    }
}