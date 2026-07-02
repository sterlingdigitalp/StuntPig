using StuntPig.Contracts.Audio;
using UnityEngine;

namespace StuntPig.Integrations.Audio
{
    public sealed class StubFeedbackController : MonoBehaviour, IGameFeedbackController
    {
        public void OnInputDetected()
        {
            UnityEngine.Debug.Log($"{nameof(StubFeedbackController)}: OnInputDetected", this);
        }

        public void OnSuccess()
        {
            UnityEngine.Debug.Log($"{nameof(StubFeedbackController)}: OnSuccess", this);
        }

        public void OnFail()
        {
            UnityEngine.Debug.Log($"{nameof(StubFeedbackController)}: OnFail", this);
        }

        public void OnLuckySave()
        {
            UnityEngine.Debug.Log($"{nameof(StubFeedbackController)}: OnLuckySave", this);
        }

        public void OnTimerComplete()
        {
            UnityEngine.Debug.Log($"{nameof(StubFeedbackController)}: OnTimerComplete", this);
        }
    }
}