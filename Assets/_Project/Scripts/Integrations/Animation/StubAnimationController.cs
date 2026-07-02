using StuntPig.Contracts.Animation;
using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    public sealed class StubAnimationController : MonoBehaviour, IStuntAnimationController
    {
        public void PlayIdle()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayIdle", this);
        }

        public void PlayReady()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayReady", this);
        }

        public void PlayStuntStart()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayStuntStart", this);
        }

        public void PlayStuntLoop()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayStuntLoop", this);
        }

        public void PlaySuccess()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlaySuccess", this);
        }

        public void PlayFail()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayFail", this);
        }

        public void PlayLuckySave()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayLuckySave", this);
        }

        public void PlayRecovery()
        {
            UnityEngine.Debug.Log($"{nameof(StubAnimationController)}: PlayRecovery", this);
        }
    }
}