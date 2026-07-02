using StuntPig.Contracts.Animation;
using StuntPig.Contracts.Audio;
using StuntPig.Contracts.Motion;
using StuntPig.Contracts.UI;
using StuntPig.Core.Core;
using StuntPig.Core.Events;
using UnityEngine;

namespace StuntPig.Integrations
{
    public sealed class GameRoot : MonoBehaviour
    {
        [SerializeField] GameBootstrap gameBootstrap;
        [SerializeField] MonoBehaviour motionInputProviderBehaviour;
        [SerializeField] MonoBehaviour animationControllerBehaviour;
        [SerializeField] MonoBehaviour gameUiControllerBehaviour;
        [SerializeField] MonoBehaviour feedbackControllerBehaviour;

        [SerializeField] Motion.ActMotionBridge actMotionBridge;
        [SerializeField] Animation.AnimationEventBridge animationEventBridge;
        [SerializeField] UI.UIEventBridge uiEventBridge;
        [SerializeField] Audio.FeedbackEventBridge feedbackEventBridge;

        public GameBootstrap GameBootstrap => gameBootstrap;
        public EventBus EventBus => gameBootstrap != null ? gameBootstrap.Context?.EventBus : null;

        public IMotionInputProvider MotionInputProvider => motionInputProviderBehaviour as IMotionInputProvider;
        public IStuntAnimationController AnimationController => animationControllerBehaviour as IStuntAnimationController;
        public IGameUIController GameUiController => gameUiControllerBehaviour as IGameUIController;
        public IGameFeedbackController FeedbackController => feedbackControllerBehaviour as IGameFeedbackController;

        public Motion.ActMotionBridge ActMotionBridge => actMotionBridge;
        public Motion.ActMotionBridge MotionInputBridge => actMotionBridge;
        public Animation.AnimationEventBridge AnimationEventBridge => animationEventBridge;
        public UI.UIEventBridge UiEventBridge => uiEventBridge;
        public Audio.FeedbackEventBridge FeedbackEventBridge => feedbackEventBridge;

        private void Awake()
        {
            if (gameBootstrap == null)
            {
                gameBootstrap = GetComponentInChildren<GameBootstrap>();
            }

            ValidateReferences();
        }

        private void ValidateReferences()
        {
            if (gameBootstrap == null)
            {
                UnityEngine.Debug.LogError($"{nameof(GameRoot)} is missing a {nameof(GameBootstrap)} reference.", this);
            }

            if (MotionInputProvider == null)
            {
                UnityEngine.Debug.LogError($"{nameof(GameRoot)} is missing a valid {nameof(IMotionInputProvider)} reference.", this);
            }

            if (AnimationController == null)
            {
                UnityEngine.Debug.LogError($"{nameof(GameRoot)} is missing a valid {nameof(IStuntAnimationController)} reference.", this);
            }

            if (GameUiController == null)
            {
                UnityEngine.Debug.LogError($"{nameof(GameRoot)} is missing a valid {nameof(IGameUIController)} reference.", this);
            }

            if (FeedbackController == null)
            {
                UnityEngine.Debug.LogError($"{nameof(GameRoot)} is missing a valid {nameof(IGameFeedbackController)} reference.", this);
            }
        }
    }
}