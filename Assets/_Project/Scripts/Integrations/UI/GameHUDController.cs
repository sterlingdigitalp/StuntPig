using StuntPig.Contracts.UI;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using UnityEngine;
using UnityEngine.UI;

namespace StuntPig.Integrations.UI
{
    public sealed class GameHUDController : MonoBehaviour, IGameUIController
    {
        [SerializeField] Text stateText;
        [SerializeField] Text scoreText;
        [SerializeField] Text timerText;
        [SerializeField] Text resultText;

        public void OnStateChanged(GameStateType previousState, GameStateType newState)
        {
            if (stateText != null)
            {
                stateText.text = $"State: {newState}";
            }
        }

        public void OnScoreChanged(int score, float comboMultiplier)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score} (x{comboMultiplier:0.0})";
            }
        }

        public void OnTimerChanged(float remainingSeconds)
        {
            if (timerText != null)
            {
                timerText.text = $"Timer: {remainingSeconds:0.0}s";
            }
        }

        public void OnResultShown(StuntOutcome outcome)
        {
            if (resultText != null)
            {
                resultText.text = $"Result: {outcome}";
            }
        }
    }
}