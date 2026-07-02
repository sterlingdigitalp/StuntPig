using StuntPig.Contracts.Animation;
using StuntPig.Core.Events;
using UnityEngine;

namespace StuntPig.Integrations.Animation
{
    /// <summary>
    /// Prototype pig animation layer driven by gameplay state and gesture events.
    /// </summary>
    public sealed class PigAnimationController : MonoBehaviour, IStuntAnimationController, IStuntGestureAnimation
    {
        [SerializeField] private bool buildPlaceholderOnAwake = true;

        private PigRig rig;
        private EventBus eventBus;
        private PigAnimationPhase phase = PigAnimationPhase.Idle;
        private float phaseTime;
        private float gestureProgress;
        private bool gestureActive;
        private float stuntStartTimer;
        private float resultHoldTimer;
        private Vector3 bodyBaseScale = Vector3.one;
        private Quaternion pigRootBaseRotation = Quaternion.identity;
        private Vector3 pigRootBasePosition = Vector3.zero;

        public PigAnimationPhase CurrentPhase => phase;

        private void Awake()
        {
            if (buildPlaceholderOnAwake && GetComponentInChildren<PigRig>() == null)
            {
                rig = PigPlaceholderFactory.Create(transform);
            }
            else
            {
                rig = GetComponentInChildren<PigRig>();
            }

            CacheBasePose();
        }

        private int currentActIndex = -1;
        private float actEnterTime;
        private bool actSpecificOverlayActive;

        public void BindEventBus(EventBus bus)
        {
            eventBus = bus;
        }

        public void OnActEntered(int actIndex)
        {
            currentActIndex = actIndex;
            actEnterTime = Time.time;
            actSpecificOverlayActive = true;
        }

        public void PlayIdle()
        {
            EnterPhase(PigAnimationPhase.Idle);
            gestureActive = false;
            gestureProgress = 0f;
        }

        public void PlayReady()
        {
            EnterPhase(PigAnimationPhase.Ready);
            EmitCue(PigAnimationCueType.ReadyPop, 1f);
        }

        public void PlayStuntStart()
        {
            EnterPhase(PigAnimationPhase.StuntStart);
            stuntStartTimer = 0f;
            EmitCue(PigAnimationCueType.StuntLaunch, 1f);
        }

        public void PlayStuntLoop()
        {
            EnterPhase(PigAnimationPhase.StuntLoop);
        }

        public void PlaySuccess()
        {
            EnterPhase(PigAnimationPhase.Success);
            resultHoldTimer = 0f;
            EmitCue(PigAnimationCueType.SuccessPose, 1f);
            EmitCue(PigAnimationCueType.Bounce, 1f);
        }

        public void PlayFail()
        {
            EnterPhase(PigAnimationPhase.Fail);
            resultHoldTimer = 0f;
            EmitCue(PigAnimationCueType.Crash, 1f);
            EmitCue(PigAnimationCueType.Impact, 0.8f);
        }

        public void PlayLuckySave()
        {
            EnterPhase(PigAnimationPhase.LuckySave);
            resultHoldTimer = 0f;
            EmitCue(PigAnimationCueType.LuckySaveMoment, 1f);
            EmitCue(PigAnimationCueType.Bounce, 0.7f);
        }

        public void PlayRecovery()
        {
            EnterPhase(PigAnimationPhase.Recovery);
            gestureActive = false;
            gestureProgress = 0f;
            EmitCue(PigAnimationCueType.RecoverySlump, 1f);
        }

        public void OnGestureStarted(int gestureId)
        {
            if (!IsGesturePhaseActive())
            {
                return;
            }

            gestureActive = true;
            gestureProgress = 0f;
            stuntStartTimer = 0f;
            EmitCue(PigAnimationCueType.GestureKick, 0.6f);
        }

        public void OnGestureUpdated(int gestureId, float progress)
        {
            if (!IsGesturePhaseActive())
            {
                return;
            }

            gestureActive = true;
            gestureProgress = Mathf.Clamp01(progress);
        }

        public void OnGestureCompleted(int gestureId, float accuracy)
        {
            if (!IsGesturePhaseActive())
            {
                return;
            }

            gestureProgress = 1f;
            EmitCue(PigAnimationCueType.Bounce, Mathf.Clamp01(accuracy));
            EmitCue(PigAnimationCueType.Impact, Mathf.Clamp01(accuracy));
        }

        public void OnGestureFailed(int gestureId, string reason)
        {
            if (!IsGesturePhaseActive())
            {
                return;
            }

            gestureActive = false;
            EmitCue(PigAnimationCueType.Crash, 0.9f);
        }

        private void Update()
        {
            if (rig == null)
            {
                return;
            }

            phaseTime += Time.deltaTime;
            ApplyPhaseAnimation();
        }

        private void CacheBasePose()
        {
            if (rig == null)
            {
                return;
            }

            bodyBaseScale = rig.Body != null ? rig.Body.localScale : Vector3.one;
            pigRootBaseRotation = rig.PigRoot != null ? rig.PigRoot.localRotation : Quaternion.identity;
            pigRootBasePosition = rig.PigRoot != null ? rig.PigRoot.localPosition : Vector3.zero;
        }

        private bool IsGesturePhaseActive()
        {
            return phase == PigAnimationPhase.StuntLoop || phase == PigAnimationPhase.StuntStart;
        }

        private void EnterPhase(PigAnimationPhase nextPhase)
        {
            if (phase == nextPhase)
            {
                phaseTime = 0f;
                return;
            }

            var previous = phase;
            phase = nextPhase;
            phaseTime = 0f;

            if (nextPhase == PigAnimationPhase.Idle || nextPhase == PigAnimationPhase.Ready)
            {
                currentActIndex = -1;
                actSpecificOverlayActive = false;
            }

            if (nextPhase == PigAnimationPhase.Ready && previous == PigAnimationPhase.Recovery)
            {
                EmitCue(PigAnimationCueType.RecoveryExhale, 1f);
            }

            eventBus?.Publish(new PigAnimationPhaseEnteredEvent(nextPhase, previous));
        }

        private void EmitCue(PigAnimationCueType cue, float intensity)
        {
            eventBus?.Publish(new PigAnimationCueEvent(cue, intensity));
        }

        private void ApplyPhaseAnimation()
        {
            ResetTransforms();

            switch (phase)
            {
                case PigAnimationPhase.Idle:
                    ApplyIdle();
                    break;
                case PigAnimationPhase.Ready:
                    ApplyReady();
                    break;
                case PigAnimationPhase.StuntStart:
                    ApplyStuntStart();
                    break;
                case PigAnimationPhase.StuntLoop:
                    ApplyStuntLoop();
                    break;
                case PigAnimationPhase.Success:
                    ApplySuccess();
                    break;
                case PigAnimationPhase.Fail:
                    ApplyFail();
                    break;
                case PigAnimationPhase.LuckySave:
                    ApplyLuckySave();
                    break;
                case PigAnimationPhase.Recovery:
                    ApplyRecovery();
                    break;
            }

            ApplyActSpecificAnimation();
            ApplyGestureOverlay();
        }

        private void ResetTransforms()
        {
            if (rig.PigRoot != null)
            {
                rig.PigRoot.localPosition = pigRootBasePosition;
                rig.PigRoot.localRotation = pigRootBaseRotation;
            }

            if (rig.Body != null)
            {
                rig.Body.localScale = bodyBaseScale;
                rig.Body.localRotation = Quaternion.identity;
            }

            if (rig.Head != null)
            {
                rig.Head.localRotation = Quaternion.identity;
            }

            if (rig.Tail != null)
            {
                rig.Tail.localRotation = Quaternion.Euler(70f, 0f, 0f);
            }

            ResetLegs();
            ResetEars();
        }

        private void ResetLegs()
        {
            if (rig.Legs == null)
            {
                return;
            }

            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] != null)
                {
                    rig.Legs[i].localRotation = Quaternion.identity;
                }
            }
        }

        private void ResetEars()
        {
            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.identity;
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.identity;
            }
        }

        private void ApplyIdle()
        {
            var breath = 1f + Mathf.Sin(phaseTime * 2.2f) * 0.04f;
            rig.Body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * breath, bodyBaseScale.z);
            rig.Head.localRotation = Quaternion.Euler(0f, Mathf.Sin(phaseTime * 1.4f) * 4f, 0f);
            AnimateEarFlutter(0.4f);
        }

        private void ApplyReady()
        {
            var pop = Mathf.Sin(Mathf.Min(phaseTime, 0.35f) / 0.35f * Mathf.PI) * 0.12f;
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, pop, 0f);
            rig.Body.localRotation = Quaternion.Euler(8f, 0f, 0f);
            rig.Body.localScale = new Vector3(bodyBaseScale.x * 1.02f, bodyBaseScale.y * 0.96f, bodyBaseScale.z * 1.02f);
            rig.Head.localRotation = Quaternion.Euler(-6f, 0f, 0f);

            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(-18f, 0f, -12f);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(-18f, 0f, 12f);
            }

            if (rig.Legs != null && rig.Legs.Length > 1 && rig.Legs[1] != null)
            {
                rig.Legs[1].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phaseTime * 10f) * 8f);
            }
        }

        private void ApplyStuntStart()
        {
            stuntStartTimer += Time.deltaTime;
            var t = Mathf.Clamp01(stuntStartTimer / 0.22f);
            var squash = t < 0.45f
                ? Mathf.Lerp(1f, 0.82f, t / 0.45f)
                : Mathf.Lerp(0.82f, 1.18f, (t - 0.45f) / 0.55f);

            rig.Body.localScale = new Vector3(bodyBaseScale.x * 1.05f, bodyBaseScale.y * squash, bodyBaseScale.z * 1.05f);
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(0f, 0.18f, t), 0f);
            rig.Head.localRotation = Quaternion.Euler(-10f * t, 0f, 0f);
        }

        private void ApplyStuntLoop()
        {
            var spin = phaseTime * (90f + gestureProgress * 120f);
            var wobbleX = Mathf.Sin(phaseTime * 9f) * (6f + gestureProgress * 10f);
            var wobbleZ = Mathf.Cos(phaseTime * 7f) * (4f + gestureProgress * 8f);

            rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(wobbleX, spin * 0.15f, wobbleZ);
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * (1f + gestureProgress * 0.08f),
                bodyBaseScale.y * (1f + gestureProgress * 0.18f),
                bodyBaseScale.z * (1f - gestureProgress * 0.04f));

            SplayLegs(18f + gestureProgress * 14f);
            AnimateTailWag(40f + gestureProgress * 30f);
        }

        private void ApplySuccess()
        {
            var hop = Mathf.Sin(Mathf.Clamp01(phaseTime / 0.45f) * Mathf.PI) * 0.45f;
            var stretch = 1f + Mathf.Sin(phaseTime * 12f) * 0.05f;

            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, hop, 0f);
            rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(0f, phaseTime * 180f, 0f);
            rig.Body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * stretch, bodyBaseScale.z);
            rig.Head.localRotation = Quaternion.Euler(Mathf.Sin(phaseTime * 16f) * 10f, 0f, 0f);
            AnimateTailWag(80f);
            FlashBody(0.35f + Mathf.Sin(phaseTime * 20f) * 0.15f);
        }

        private void ApplyFail()
        {
            var fall = Mathf.Clamp01(phaseTime / 0.35f);
            rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, 78f, fall));
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(0f, -0.18f, fall), 0f);
            rig.Head.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 24f, fall), 0f, 0f);

            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(20f, 0f, -30f);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(20f, 0f, 30f);
            }

            CollapseLegs(fall);
        }

        private void ApplyLuckySave()
        {
            var wobble = Mathf.Sin(phaseTime * 18f) * Mathf.Exp(-phaseTime * 2.2f) * 18f;
            var bounce = Mathf.Abs(Mathf.Sin(phaseTime * 10f)) * Mathf.Exp(-phaseTime * 1.8f) * 0.25f;

            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, bounce, 0f);
            rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(0f, wobble, wobble * 0.5f);
            rig.Head.localRotation = Quaternion.Euler(0f, Mathf.Sin(phaseTime * 24f) * 20f, 0f);
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * (1f + Mathf.Sin(phaseTime * 14f) * 0.08f),
                bodyBaseScale.y * (1f + Mathf.Sin(phaseTime * 14f) * 0.12f),
                bodyBaseScale.z);
            AnimateTailWag(120f);
        }

        private void ApplyRecovery()
        {
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, -0.12f, 0f);
            var pant = 1f + Mathf.Sin(phaseTime * 8f) * 0.05f;
            rig.Body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * pant, bodyBaseScale.z);
            rig.Head.localRotation = Quaternion.Euler(Mathf.Sin(phaseTime * 2.5f) * 5f + 10f, 0f, 0f);
            rig.Body.localRotation = Quaternion.Euler(10f, 0f, 0f);

            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(16f, 0f, -18f);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(16f, 0f, 18f);
            }

            TuckLegs();
        }

        private void ApplyActSpecificAnimation()
        {
            if (!actSpecificOverlayActive || currentActIndex < 0) return;

            var actTime = Time.time - actEnterTime;

            switch (currentActIndex)
            {
                case 0:
                    ApplyAct0Ready(actTime);
                    break;
                case 1:
                    ApplyAct1Approach(actTime);
                    break;
                case 5:
                    ApplyAct5Launch(actTime);
                    break;
                case 6:
                    ApplyAct6Flip(actTime);
                    break;
                case 9:
                    ApplyAct9Landing(actTime);
                    break;
                case 10:
                    ApplyAct10Celebrate(actTime);
                    break;
            }
        }

        private void ApplyAct0Ready(float actTime)
        {
            const float breathHz = 1.3f;
            var breath = 1f + Mathf.Sin(actTime * breathHz * Mathf.PI * 2f) * 0.035f;
            rig.Body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * breath, bodyBaseScale.z);

            var headYaw = Mathf.Sin(actTime * 0.55f) * 4f + Mathf.Sin(actTime * 1.25f) * 1.5f;
            var headPitch = Mathf.Sin(actTime * 0.38f) * 2.5f;

            var playerLook = Beat01(actTime, 1.92f, 0.52f);
            if (playerLook > 0f)
            {
                headYaw = Mathf.Lerp(headYaw, 0f, playerLook);
                headPitch = Mathf.Lerp(headPitch, -7f, playerLook);
            }

            if (actTime > 4.5f)
            {
                var anticipation = Mathf.Clamp01((actTime - 4.5f) / 0.35f);
                headPitch = Mathf.Lerp(headPitch, -10f, anticipation);
                headYaw = Mathf.Lerp(headYaw, 0f, anticipation * 0.6f);
                var nervousJitter = Mathf.Sin(actTime * 62f) * anticipation * 1.5f;
                rig.Body.localRotation *= Quaternion.Euler(0f, nervousJitter * 0.35f, nervousJitter);
                rig.Body.localScale = new Vector3(
                    rig.Body.localScale.x * (1f + anticipation * 0.03f),
                    rig.Body.localScale.y * (1f - anticipation * 0.04f),
                    rig.Body.localScale.z * (1f + anticipation * 0.03f));
            }

            rig.Head.localRotation = Quaternion.Euler(headPitch, headYaw, 0f);

            var earTilt = -20f + Mathf.Sin(actTime * 1.25f) * 2f;
            var leftTwitch = Beat01(actTime, 2.45f, 0.18f) * 16f + Beat01(actTime, 4.02f, 0.16f) * 10f;
            var rightTwitch = Beat01(actTime, 3.25f, 0.18f) * 14f + Beat01(actTime, 4.26f, 0.16f) * 12f;
            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(earTilt - leftTwitch * 0.3f, 0f, -10f - leftTwitch);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(earTilt - rightTwitch * 0.3f, 0f, 10f + rightTwitch);
            }

            if (rig.Tail != null)
            {
                var tailTip = Mathf.Sin(actTime * 5.3f) * 8f + playerLook * 10f;
                rig.Tail.localRotation = Quaternion.Euler(70f, tailTip, playerLook * -7f);
            }

            ApplyHoofTapBeat(actTime, 0.30f, 0.28f, 1, 14f);
            ApplyHoofTapBeat(actTime, 0.82f, 0.22f, 0, 8f);
            ApplyHoofTapBeat(actTime, 1.60f, 0.30f, 1, 12f);
            ApplyHoofTapBeat(actTime, 2.80f, 0.30f, 0, 10f);
            ApplyHoofTapBeat(actTime, 4.10f, 0.28f, 1, 16f);
        }

        private void ApplyHoofTapBeat(float actTime, float beatStart, float beatDuration, int legIndex, float angle)
        {
            var local = actTime - beatStart;
            if (local < 0f || local > beatDuration || rig.Legs == null || rig.Legs.Length <= legIndex || rig.Legs[legIndex] == null)
            {
                return;
            }

            var tap = Mathf.Sin(local / beatDuration * Mathf.PI) * angle;
            rig.Legs[legIndex].localRotation = Quaternion.Euler(0f, 0f, tap);
            rig.Body.localRotation *= Quaternion.Euler(0f, 0f, (legIndex == 0 ? -1f : 1f) * tap * 0.08f);
        }

        private void ApplyAct1Approach(float actTime)
        {
            var pumpPhase = (actTime * 0.75f) % 1f;
            var pumpSin = Mathf.Sin(pumpPhase * Mathf.PI * 2f);
            var centerCross = Mathf.Pow(1f - Mathf.Abs(pumpSin), 3f);
            var catchWobble = Mathf.Sin(actTime * 13f) * centerCross * 2.2f;
            var gestureBoost = Mathf.Lerp(0.85f, 1.15f, Mathf.Clamp01(gestureProgress));
            var leanAmount = pumpSin * 14f * gestureBoost + catchWobble;
            var leanDirection = leanAmount >= 0f ? 1f : -1f;

            rig.Body.localRotation *= Quaternion.Euler(0f, 0f, leanAmount);
            rig.Head.localRotation *= Quaternion.Euler(0f, leanDirection * Mathf.Clamp(Mathf.Abs(leanAmount) * 0.42f, 0f, 8f), -leanAmount * 0.16f);

            var squashX = 1f + Mathf.Abs(leanAmount) * 0.006f;
            var squashY = 1f - Mathf.Abs(leanAmount) * 0.004f;
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * squashX,
                bodyBaseScale.y * squashY,
                bodyBaseScale.z);

            if (rig.Tail != null)
            {
                var delayedLean = Mathf.Sin(((actTime - 0.08f) * 0.75f) * Mathf.PI * 2f) * 14f;
                rig.Tail.localRotation = Quaternion.Euler(70f + delayedLean * 1.5f, delayedLean * 1.4f, -leanAmount * 0.35f);
            }

            SetAsymmetricEars(leanAmount, 0.55f);
            CompressLegsForLean(leanAmount);
        }

        private void ApplyAct5Launch(float actTime)
        {
            const float preloadDuration = 0.08f;
            const float snapDuration = 0.16f;
            const float airborneHold = 0.14f;
            const float peakHeight = 0.30f;
            const float peakStretchY = 1.30f;
            const float peakStretchXZ = 0.82f;

            if (actTime <= preloadDuration)
            {
                var t = Mathf.Clamp01(actTime / preloadDuration);
                var squash = Mathf.Lerp(1f, 0.75f, Smooth01(t));
                rig.Body.localScale = new Vector3(
                    bodyBaseScale.x * Mathf.Lerp(1f, 1.24f, t),
                    bodyBaseScale.y * squash,
                    bodyBaseScale.z * Mathf.Lerp(1f, 1.18f, t));
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(0f, -0.035f, t), 0f);
                rig.Head.localRotation *= Quaternion.Euler(8f * t, 0f, 0f);
                SetEars(18f, -18f, 18f);
                TuckLegs();
                return;
            }

            if (actTime <= preloadDuration + snapDuration)
            {
                var t = Mathf.Clamp01((actTime - preloadDuration) / snapDuration);
                var impulse = EaseOutBack(t);
                rig.Body.localScale = new Vector3(
                    bodyBaseScale.x * Mathf.Lerp(1.24f, peakStretchXZ, t),
                    bodyBaseScale.y * Mathf.Lerp(0.75f, peakStretchY, impulse),
                    bodyBaseScale.z * Mathf.Lerp(1.18f, peakStretchXZ, t));
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(-0.035f, peakHeight, impulse), 0f);
                rig.Head.localRotation *= Quaternion.Euler(Mathf.Lerp(8f, -20f, t), 0f, 0f);

                if (rig.Tail != null)
                {
                    rig.Tail.localRotation = Quaternion.Euler(70f - t * 24f, t * 310f, 0f);
                }

                SetEars(Mathf.Lerp(18f, -22f, t), Mathf.Lerp(-18f, -8f, t), Mathf.Lerp(18f, 8f, t));
                SplayLegs(Mathf.Lerp(8f, 26f, t));
                return;
            }

            if (actTime <= preloadDuration + snapDuration + airborneHold)
            {
                rig.Body.localScale = new Vector3(
                    bodyBaseScale.x * peakStretchXZ,
                    bodyBaseScale.y * peakStretchY,
                    bodyBaseScale.z * peakStretchXZ);
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, peakHeight, 0f);
                rig.Head.localRotation *= Quaternion.Euler(-18f, Mathf.Sin(actTime * 18f) * 3f, 0f);
                SetEars(-22f, -10f, 10f);
                SplayLegs(24f);
                return;
            }

            var settleT = Mathf.Clamp01((actTime - preloadDuration - snapDuration - airborneHold) / 0.22f);
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(peakHeight, 0.16f, Smooth01(settleT)), 0f);
            var settleScale = Mathf.Lerp(peakStretchY, 1.04f, Smooth01(settleT));
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * Mathf.Lerp(peakStretchXZ, 1f, settleT),
                bodyBaseScale.y * settleScale,
                bodyBaseScale.z * Mathf.Lerp(peakStretchXZ, 1f, settleT));
        }

        private void ApplyAct6Flip(float actTime)
        {
            var fear = Mathf.Clamp01(Mathf.Max(gestureProgress, Mathf.Clamp01(actTime / 1.2f)));
            var spinRate = Mathf.Lerp(70f, 145f, fear);
            var spin = actTime * spinRate;
            var readableRoll = Mathf.Sin(spin * Mathf.Deg2Rad) * Mathf.Lerp(9f, 16f, fear);
            var hoverWobble = Mathf.Sin(actTime * 3.2f) * Mathf.Lerp(3f, 7f, fear);

            rig.PigRoot.localRotation *= Quaternion.Euler(hoverWobble, readableRoll * 0.45f, readableRoll);

            if (rig.Tail != null)
            {
                var tailRpm = Mathf.Lerp(90f, 470f, Smooth01(fear));
                rig.Tail.localRotation = Quaternion.Euler(58f, actTime * tailRpm, -readableRoll * 0.5f);
            }

            if (rig.Head != null)
            {
                var boardTrack = Mathf.Sin(actTime * 4.1f) * Mathf.Lerp(9f, 17f, fear);
                var scaredPitch = Mathf.Lerp(-4f, -13f, fear) + Mathf.Sin(actTime * 7.5f) * 2.2f;
                rig.Head.localRotation = Quaternion.Euler(scaredPitch, boardTrack, -readableRoll * 0.35f);
            }

            SetEars(Mathf.Lerp(8f, 24f, fear), Mathf.Lerp(-12f, -30f, fear), Mathf.Lerp(12f, 30f, fear));
            ScrambleLegs(fear, actTime);

            var stretch = 1f + fear * 0.07f;
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * Mathf.Lerp(1f, 0.92f, fear),
                bodyBaseScale.y * (1f + fear * 0.08f),
                bodyBaseScale.z);
        }

        private void ApplyAct9Landing(float actTime)
        {
            if (phase == PigAnimationPhase.LuckySave) return;

            const float anticipationDuration = 0.10f;
            const float impactDuration = 0.08f;
            const float impactHold = 0.09f;
            const float recoveryDuration = 0.42f;
            const float compressedScaleY = 0.70f;

            if (actTime < anticipationDuration)
            {
                var anticipation = Mathf.Clamp01(actTime / anticipationDuration);
                var stretch = 1f + anticipation * 0.06f;
                rig.Body.localScale = new Vector3(bodyBaseScale.x, bodyBaseScale.y * stretch, bodyBaseScale.z);
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, anticipation * 0.04f, 0f);
                rig.Head.localRotation *= Quaternion.Euler(-6f * anticipation, 0f, 0f);
                SetEars(-12f, -8f, 8f);
                BendLegs(anticipation * 0.35f);
                return;
            }

            var impactStart = anticipationDuration;
            if (actTime < impactStart + impactDuration)
            {
                var impactT = Mathf.Clamp01((actTime - impactStart) / impactDuration);
                var squash = Mathf.Lerp(1f, compressedScaleY, impactT);
                rig.Body.localScale = new Vector3(
                    bodyBaseScale.x * (1f + (1f - squash) * 0.55f),
                    bodyBaseScale.y * squash,
                    bodyBaseScale.z * (1f + (1f - squash) * 0.25f));
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, -0.12f * impactT, 0f);
                rig.Head.localRotation *= Quaternion.Euler(Mathf.Lerp(-6f, 12f, impactT), 0f, 0f);
                SetEars(Mathf.Lerp(-12f, 25f, impactT), Mathf.Lerp(-8f, -28f, impactT), Mathf.Lerp(8f, 28f, impactT));
                BendLegs(impactT);
                return;
            }

            var holdStart = impactStart + impactDuration;
            if (actTime < holdStart + impactHold)
            {
                rig.Body.localScale = new Vector3(
                    bodyBaseScale.x * 1.18f,
                    bodyBaseScale.y * compressedScaleY,
                    bodyBaseScale.z * 1.08f);
                rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, -0.12f, 0f);
                rig.Head.localRotation *= Quaternion.Euler(14f, 0f, 0f);
                SetEars(26f, -30f, 30f);
                BendLegs(1f);
                return;
            }

            var recoveryStart = holdStart + impactHold;
            var recoveryT = Mathf.Clamp01((actTime - recoveryStart) / recoveryDuration);
            var easedRecovery = 1f - Mathf.Pow(1f - recoveryT, 2.2f);
            var recoveryScale = Mathf.Lerp(compressedScaleY, 1f, easedRecovery);
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * Mathf.Lerp(1.18f, 1f, easedRecovery),
                bodyBaseScale.y * recoveryScale,
                bodyBaseScale.z * Mathf.Lerp(1.08f, 1f, easedRecovery));
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, Mathf.Lerp(-0.12f, 0f, easedRecovery), 0f);
            rig.Head.localRotation *= Quaternion.Euler(Mathf.Lerp(14f, -5f, Smooth01(recoveryT)), 0f, 0f);
            SetEars(Mathf.Lerp(26f, -14f, Mathf.Clamp01((recoveryT - 0.45f) / 0.55f)), -18f, 18f);
            BendLegs(Mathf.Lerp(1f, 0f, easedRecovery));

            var relief = Beat01(actTime, 0.95f, 0.42f);
            if (relief > 0f)
            {
                rig.Head.localRotation *= Quaternion.Euler(-8f * relief, 0f, 0f);
                rig.Body.localRotation *= Quaternion.Euler(-4f * relief, 0f, 0f);
                if (rig.Tail != null)
                {
                    rig.Tail.localRotation = Quaternion.Euler(70f, Mathf.Sin(actTime * 18f) * relief * 14f, 0f);
                }
            }
        }

        private void ApplyAct10Celebrate(float actTime)
        {
            if (phase == PigAnimationPhase.Fail) return;

            var realization = Mathf.Clamp01(actTime / 0.65f);
            rig.Body.localRotation = Quaternion.Euler(Mathf.Lerp(6f, -7f, Smooth01(realization)), 0f, 0f);
            rig.Body.localScale = new Vector3(
                bodyBaseScale.x * Mathf.Lerp(1f, 0.94f, realization),
                bodyBaseScale.y * Mathf.Lerp(1f, 1.10f, realization),
                bodyBaseScale.z * Mathf.Lerp(1f, 0.96f, realization));

            var hopT = Mathf.Clamp01((actTime - 0.55f) / 0.42f);
            var hop = Mathf.Sin(hopT * Mathf.PI) * 0.34f;
            rig.PigRoot.localPosition = pigRootBasePosition + new Vector3(0f, hop, 0f);

            if (actTime > 0.70f && actTime < 1.28f)
            {
                var spinT = Mathf.Clamp01((actTime - 0.70f) / 0.58f);
                rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(0f, spinT * 180f, 0f);
            }

            if (actTime >= 0.85f && actTime < 1.15f)
            {
                if (rig.EarLeft != null) rig.EarLeft.localRotation = Quaternion.Euler(-18f, 0f, -12f);
                if (rig.EarRight != null) rig.EarRight.localRotation = Quaternion.Euler(-18f, 0f, 12f);
            }

            if (actTime >= 1.30f && actTime < 2.35f)
            {
                var pride = Beat01(actTime, 1.30f, 1.05f);
                rig.PigRoot.localRotation = pigRootBaseRotation;
                rig.Body.localRotation = Quaternion.Euler(-10f * pride, 0f, 0f);
                rig.Head.localRotation = Quaternion.Euler(-10f * pride, Mathf.Sin(actTime * 4f) * 2f, 0f);
                if (rig.Tail != null) rig.Tail.localRotation = Quaternion.Euler(70f, Mathf.Sin(actTime * 22f) * 26f, 0f);
            }

            if (actTime >= 2.60f && actTime < 3.35f)
            {
                var bowT = Mathf.Clamp01((actTime - 2.60f) / 0.75f);
                var bow = bowT < 0.35f ? Smooth01(bowT / 0.35f) : bowT < 0.82f ? 1f : 1f - Smooth01((bowT - 0.82f) / 0.18f);
                rig.PigRoot.localRotation = pigRootBaseRotation * Quaternion.Euler(0f, 0f, 0f);
                rig.Body.localRotation = Quaternion.Euler(20f * bow, 0f, 0f);
                rig.Head.localRotation = Quaternion.Euler(8f * bow, 0f, 0f);
                SetEars(Mathf.Lerp(-18f, 6f, bow), -12f, 12f);
            }

            if (actTime >= 4.75f && actTime < 5.65f)
            {
                var glance = Beat01(actTime, 4.75f, 0.90f);
                rig.Head.localRotation = Quaternion.Euler(-6f * glance, Mathf.Lerp(0f, -14f, glance), 0f);
                rig.Body.localRotation *= Quaternion.Euler(0f, 0f, 3f * glance);
                if (rig.EarLeft != null) rig.EarLeft.localRotation = Quaternion.Euler(-18f, 0f, -8f - glance * 10f);
                if (rig.EarRight != null) rig.EarRight.localRotation = Quaternion.Euler(-12f, 0f, 8f + Mathf.Sin((actTime - 4.75f) * 18f) * glance * 5f);
                if (rig.Tail != null) rig.Tail.localRotation = Quaternion.Euler(70f, Mathf.Sin(actTime * 18f) * 18f * glance, 0f);
            }

            if (actTime >= 5.65f)
            {
                rig.Head.localRotation = Quaternion.Euler(-3f, Mathf.Sin(actTime * 2.2f) * 4f, 0f);
                if (rig.Tail != null) rig.Tail.localRotation = Quaternion.Euler(70f, Mathf.Sin(actTime * 7f) * 12f, 0f);
            }
        }

        private static float Beat01(float time, float start, float duration)
        {
            var local = time - start;
            if (local < 0f || local > duration)
            {
                return 0f;
            }

            return Mathf.Sin(local / duration * Mathf.PI);
        }

        private static float Smooth01(float value)
        {
            value = Mathf.Clamp01(value);
            return value * value * (3f - 2f * value);
        }

        private static float EaseOutBack(float value)
        {
            value = Mathf.Clamp01(value);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(value - 1f, 3f) + c1 * Mathf.Pow(value - 1f, 2f);
        }

        private void SetEars(float pitch, float leftRoll, float rightRoll)
        {
            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(pitch, 0f, leftRoll);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(pitch, 0f, rightRoll);
            }
        }

        private void SetAsymmetricEars(float leanAmount, float intensity)
        {
            var lean = Mathf.Clamp(leanAmount / 15f, -1f, 1f);
            var leftInside = lean < 0f ? Mathf.Abs(lean) : 0f;
            var rightInside = lean > 0f ? Mathf.Abs(lean) : 0f;

            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(
                    Mathf.Lerp(-8f, 18f, leftInside * intensity),
                    0f,
                    Mathf.Lerp(-10f, -26f, Mathf.Abs(lean) * intensity));
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(
                    Mathf.Lerp(-8f, 18f, rightInside * intensity),
                    0f,
                    Mathf.Lerp(10f, 26f, Mathf.Abs(lean) * intensity));
            }
        }

        private void CompressLegsForLean(float leanAmount)
        {
            if (rig.Legs == null)
            {
                return;
            }

            var lean = Mathf.Clamp(leanAmount / 15f, -1f, 1f);
            var compression = Mathf.Abs(lean);
            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] == null)
                {
                    continue;
                }

                var side = i % 2 == 0 ? -1f : 1f;
                var inside = Mathf.Sign(lean) == Mathf.Sign(side) ? 1f : 0.45f;
                rig.Legs[i].localRotation = Quaternion.Euler(
                    compression * 18f * inside,
                    0f,
                    -side * compression * 10f);
            }
        }

        private void BendLegs(float amount)
        {
            if (rig.Legs == null)
            {
                return;
            }

            amount = Mathf.Clamp01(amount);
            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] == null)
                {
                    continue;
                }

                var side = i % 2 == 0 ? -1f : 1f;
                rig.Legs[i].localRotation = Quaternion.Euler(24f * amount, 0f, side * 12f * amount);
            }
        }

        private void ScrambleLegs(float fear, float actTime)
        {
            if (rig.Legs == null)
            {
                return;
            }

            fear = Mathf.Clamp01(fear);
            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] == null)
                {
                    continue;
                }

                var phaseOffset = i * 1.7f;
                var kick = Mathf.Sin(actTime * 12f + phaseOffset) * fear;
                var side = i % 2 == 0 ? -1f : 1f;
                rig.Legs[i].localRotation = Quaternion.Euler(
                    18f + kick * 12f,
                    0f,
                    side * (10f + Mathf.Abs(kick) * 14f));
            }
        }

        private void ApplyGestureOverlay()
        {
            if (!gestureActive || !IsGesturePhaseActive())
            {
                return;
            }

            var actSixDamping = currentActIndex == 6 ? 0.35f : 1f;
            var lean = gestureProgress * 16f * actSixDamping;
            var shake = Mathf.Sin(phaseTime * 24f) * gestureProgress * 6f * actSixDamping;
            rig.Body.localRotation *= Quaternion.Euler(lean, shake, shake * 0.5f);
            rig.PigRoot.localRotation *= Quaternion.Euler(0f, gestureProgress * 25f * actSixDamping, 0f);
        }

        private void AnimateEarFlutter(float amount)
        {
            if (rig.EarLeft != null)
            {
                rig.EarLeft.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phaseTime * 5f) * amount);
            }

            if (rig.EarRight != null)
            {
                rig.EarRight.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Sin(phaseTime * 5f) * amount);
            }
        }

        private void AnimateTailWag(float speed)
        {
            if (rig.Tail != null)
            {
                rig.Tail.localRotation = Quaternion.Euler(70f, Mathf.Sin(phaseTime * speed) * 35f, 0f);
            }
        }

        private void SplayLegs(float angle)
        {
            if (rig.Legs == null)
            {
                return;
            }

            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] == null)
                {
                    continue;
                }

                var outward = i < 2 ? -1f : 1f;
                var side = i % 2 == 0 ? -1f : 1f;
                rig.Legs[i].localRotation = Quaternion.Euler(0f, 0f, side * outward * angle);
            }
        }

        private void CollapseLegs(float amount)
        {
            if (rig.Legs == null)
            {
                return;
            }

            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] != null)
                {
                    rig.Legs[i].localRotation = Quaternion.Euler(30f * amount, 0f, (i % 2 == 0 ? -1f : 1f) * 20f * amount);
                }
            }
        }

        private void TuckLegs()
        {
            if (rig.Legs == null)
            {
                return;
            }

            for (var i = 0; i < rig.Legs.Length; i++)
            {
                if (rig.Legs[i] != null)
                {
                    rig.Legs[i].localRotation = Quaternion.Euler(24f, 0f, 0f);
                }
            }
        }

        private void FlashBody(float amount)
        {
            if (rig.BodyRenderer == null)
            {
                return;
            }

            rig.BodyRenderer.material.color = Color.Lerp(
                new Color(1f, 0.71f, 0.76f),
                new Color(1f, 0.9f, 0.55f),
                Mathf.Clamp01(amount));
        }
    }
}
