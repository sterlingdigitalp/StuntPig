using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;

namespace StuntPig.Contracts.UI
{
    public interface IGameUIController
    {
        void OnStateChanged(GameStateType previousState, GameStateType newState);
        void OnScoreChanged(int score, float comboMultiplier);
        void OnTimerChanged(float remainingSeconds);
        void OnResultShown(StuntOutcome outcome);
    }
}