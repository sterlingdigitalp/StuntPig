using StuntPig.Contracts.Animation;
using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    /// <summary>
    /// Optional editor-only animation debug shortcuts layered on top of gameplay debug keys.
    /// </summary>
    public sealed class PigAnimationDebugController : MonoBehaviour
    {
        [SerializeField] private PigAnimationController pigAnimationController;
        [SerializeField] private bool enableAnimationDebugKeys;

        public bool EnableAnimationDebugKeys
        {
            get => enableAnimationDebugKeys;
            set => enableAnimationDebugKeys = value;
        }

        private void Awake()
        {
            if (pigAnimationController == null)
            {
                pigAnimationController = GetComponentInChildren<PigAnimationController>();
            }
        }

        private void Update()
        {
            if (!enableAnimationDebugKeys || pigAnimationController == null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                pigAnimationController.PlayIdle();
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                pigAnimationController.PlayReady();
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                pigAnimationController.PlaySuccess();
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                pigAnimationController.PlayFail();
            }

            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                pigAnimationController.PlayLuckySave();
            }

            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                pigAnimationController.PlayRecovery();
            }
        }
    }
}
