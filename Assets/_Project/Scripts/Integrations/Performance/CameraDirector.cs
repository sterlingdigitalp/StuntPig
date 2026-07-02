using System.Collections;
using System.Collections.Generic;
using StuntPig.Core.Events;
using UnityEngine;

namespace StuntPig.Integrations.Performance
{
    public sealed class CameraDirector : MonoBehaviour
    {
        [SerializeField] private Transform defaultTarget;
        [SerializeField] private float blendDuration = 0.5f;

        private readonly Dictionary<string, ShotDef> shotLibrary = new();
        private EventBus eventBus;
        private Camera targetCamera;
        private ShotDef currentShot;
        private bool isShaking;
        private float shakeTimer;
        private float shakeDuration;
        private float shakeAmplitude;
        private float shotEnterTime;
        private Vector3 defaultPosition;
        private Quaternion defaultRotation;
        private float defaultFov;
        private bool isOrbiting;
        private float orbitStartTime;
        private float orbitDuration;
        private float orbitArcDegrees;
        private Vector3 orbitCenter;
        private float orbitRadius;
        private Vector3 orbitStartDir;
        private bool isCraning;
        private float craneStartTime;
        private float craneDuration;
        private Vector3 craneStartPosition;
        private Vector3 craneEndPosition;
        private float craneStartHeight;
        private float craneEndHeight;
        private bool isDollyActive;
        private float dollyStartTime;
        private bool isCrashZooming;
        private float crashZoomStartTime;
        private float crashZoomDuration;
        private float crashZoomStartDist;
        private float crashZoomEndDist;
        private bool isBlending;
        private float blendStartTime;
        private float activeBlendDuration;
        private Vector3 blendStartPosition;
        private Vector3 blendTargetPosition;
        private Quaternion blendStartRotation;
        private Quaternion blendTargetRotation;
        private float blendStartFov;
        private float blendTargetFov;
        private string currentShotId = string.Empty;
        private bool luckySignatureSubscribed;

        public string CurrentShotId => currentShotId;
        public bool IsShaking => isShaking;
        public bool IsBlending => isBlending;
        public Vector3 BlendStartPosition => blendStartPosition;
        public bool IsLuckySignatureActive => string.Equals(currentShotId, "S_LUCKY_SIGNATURE", System.StringComparison.Ordinal);

        public void SetEventBus(EventBus bus)
        {
            UnsubscribeLuckySignature();
            eventBus = bus;
            SubscribeLuckySignature();
        }

        private void Awake()
        {
            targetCamera = Camera.main;
            if (targetCamera != null)
            {
                defaultPosition = targetCamera.transform.position;
                defaultRotation = targetCamera.transform.rotation;
                defaultFov = targetCamera.fieldOfView;
            }

            BuildShotLibrary();
        }

        private void OnEnable()
        {
            SubscribeLuckySignature();
        }

        private void OnDisable()
        {
            UnsubscribeLuckySignature();
        }

        private void LateUpdate()
        {
            if (targetCamera == null) return;

            if (isBlending)
            {
                ApplyBlend();
            }

            if (isShaking)
            {
                ApplyShake();
            }

            if (isOrbiting)
            {
                ApplyOrbit();
            }

            if (isCraning)
            {
                ApplyCrane();
            }

            if (isCrashZooming)
            {
                ApplyCrashZoom();
            }
        }

        public void OnActStarted(int actIndex, string shotId)
        {
            if (targetCamera == null) return;

            var resolvedShotId = string.IsNullOrEmpty(shotId) ? "S_HERO_M" : shotId;
            if (!shotLibrary.TryGetValue(resolvedShotId, out var shot))
            {
                resolvedShotId = "S_HERO_M";
                shot = shotLibrary.ContainsKey("S_HERO_M") ? shotLibrary["S_HERO_M"] : null;
            }

            if (shot == null) return;

            currentShot = shot;
            currentShotId = resolvedShotId;
            shotEnterTime = Time.time;
            ResetMotionFlags();

            var targetPos = ResolveShotPosition(shot);
            var lookTarget = shot.LookAtTarget
                ? (defaultTarget != null ? defaultTarget.position : Vector3.zero)
                : defaultTarget?.position ?? Vector3.zero;
            var targetRot = ResolveShotRotation(shot, targetPos, lookTarget);

            if (shot.Cut)
            {
                targetCamera.transform.position = targetPos;
                targetCamera.transform.rotation = targetRot;
                targetCamera.fieldOfView = shot.Fov;
            }
            else
            {
                StartBlend(targetPos, targetRot, shot.Fov);
            }

            if (shot.OrbitDegrees > 0f)
            {
                StartOrbit(shot);
            }

            if (shot.CraneDuration > 0f)
            {
                StartCrane(shot, targetPos);
            }

            if (shot.CrashZoomDuration > 0f)
            {
                StartCrashZoom(shot);
            }

            if (shot.HandheldIntensity > 0f)
            {
                isShaking = true;
                shakeDuration = 999f;
                shakeAmplitude = shot.HandheldIntensity;
                shakeTimer = 0f;
            }

            if (shot.ShakeDuration > 0f)
            {
                const float impactAnticipationDelay = 0.10f;
                StartCoroutine(DelayedImpactShake(impactAnticipationDelay, shot.ShakeDuration, shot.ShakeAmplitude));
            }
        }

        private IEnumerator DelayedImpactShake(float anticipationDelay, float duration, float amplitude)
        {
            if (anticipationDelay > 0f)
            {
                yield return new WaitForSecondsRealtime(anticipationDelay);
            }

            ApplyImpactShake(duration, amplitude);
        }

        public void ApplyImpactShake(float duration = 0.35f, float amplitude = 1f)
        {
            isShaking = true;
            shakeDuration = duration;
            shakeAmplitude = amplitude * 0.12f;
            shakeTimer = 0f;
        }

        public void ApplyLuckySignature()
        {
            if (targetCamera == null) return;

            var lucky = shotLibrary["S_LUCKY_SIGNATURE"];
            currentShot = lucky;
            currentShotId = "S_LUCKY_SIGNATURE";
            shotEnterTime = Time.time;
            ResetMotionFlags();

            StartCoroutine(LuckySequence());
        }

        private System.Collections.IEnumerator LuckySequence()
        {
            var originPos = targetCamera.transform.position;
            var originRot = targetCamera.transform.rotation;
            var originFov = targetCamera.fieldOfView;

            var wormPos = defaultTarget != null
                ? defaultTarget.position + new Vector3(0f, -0.2f, 0f) + targetCamera.transform.right * -0.1f
                : targetCamera.transform.position;
            var wormTarget = defaultTarget != null
                ? defaultTarget.position + new Vector3(0f, 0.3f, 0f)
                : targetCamera.transform.position + targetCamera.transform.forward * 3f;

            var t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                var p = Mathf.Clamp01(t / 0.3f);
                targetCamera.transform.position = Vector3.Lerp(originPos, wormPos, p);
                targetCamera.transform.LookAt(wormTarget);
                targetCamera.fieldOfView = Mathf.Lerp(originFov, 52f, p);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.1f);

            t = 0f;
            var freezeStart = Time.time;
            var freezeDuration = 0.133f;
            while (Time.time - freezeStart < freezeDuration)
            {
                yield return null;
            }

            t = 0f;
            var heroPos = defaultTarget != null
                ? defaultTarget.position + new Vector3(0f, 0.6f, 0f) + targetCamera.transform.forward * -4.5f
                : targetCamera.transform.position;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                var p = Mathf.Clamp01(t / 0.3f);
                targetCamera.transform.position = Vector3.Lerp(wormPos, heroPos, p);
                targetCamera.transform.LookAt(defaultTarget != null ? defaultTarget.position : Vector3.zero);
                targetCamera.fieldOfView = Mathf.Lerp(52f, 42f, p);
                yield return null;
            }
        }

        private void BuildShotLibrary()
        {
            shotLibrary["S_HERO_M"] = new ShotDef(4.5f, 1.1f, 42f, 0.15f, cut: false, handheld: 0.002f);
            shotLibrary["S_TRACK_L"] = new ShotDef(4f, 0.4f, 50f, 0.0f, lookAtTarget: true);
            shotLibrary["S_SIDE_M"] = new ShotDef(5f, 1f, 40f, 0f, handheld: 0.003f);
            shotLibrary["S_CHASE_R"] = new ShotDef(5.5f, 1.2f, 38f, 0f);
            shotLibrary["S_HERO_L"] = new ShotDef(3.2f, 0.6f, 48f, 0.08f);
            shotLibrary["S_WIDE_S"] = new ShotDef(7f, 1.5f, 35f, 0.3f, cut: true);
            shotLibrary["S_ORBIT_Q"] = new ShotDef(5f, 1.3f, 40f, 0f, orbitDegrees: 90f, orbitDuration: 4f, lookAtTarget: true);
            shotLibrary["S_CLOSE_F"] = new ShotDef(2.8f, 0.9f, 45f, 0f, crashZoomDist: 0.6f, crashZoomDuration: 0.25f, lookAtTarget: true);
            shotLibrary["S_POV_P"] = new ShotDef(1.2f, 0.5f, 55f, 0f, lookAtTarget: true);
            shotLibrary["S_IMPACT_L"] = new ShotDef(3f, 0.25f, 52f, 0f, shakeDuration: 0.35f, shakeAmplitude: 1f, lookAtTarget: true);
            shotLibrary["S_CELEB_W"] = new ShotDef(8.5f, 2.5f, 32f, 0f, craneUpDuration: 3f, lookAtTarget: true);
            shotLibrary["S_COMEDY_P"] = new ShotDef(3.5f, 1f, 42f, 0f, cut: true);
            shotLibrary["S_LUCKY_SIGNATURE"] = new ShotDef(3f, 0.25f, 52f, 0f, lookAtTarget: true);
        }

        private Vector3 ResolveShotPosition(ShotDef shot)
        {
            if (defaultTarget == null)
            {
                return defaultPosition;
            }

            var targetPos = defaultTarget.position;
            if (shot.Height > 0.3f)
            {
                targetPos.y += 0.3f;
            }

            var flatDir = targetCamera.transform.forward;
            flatDir.y = 0f;
            flatDir.Normalize();

            return targetPos + new Vector3(0f, shot.Height, 0f) - flatDir * shot.Distance;
        }

        private Quaternion ResolveShotRotation(ShotDef shot, Vector3 cameraPosition, Vector3 lookTarget)
        {
            var dir = lookTarget - cameraPosition;
            if (dir.sqrMagnitude < 0.001f)
            {
                return defaultRotation;
            }
            return Quaternion.LookRotation(dir.normalized, Vector3.up);
        }

        private void StartBlend(Vector3 targetPosition, Quaternion targetRotation, float targetFov)
        {
            isBlending = true;
            blendStartTime = Time.time;
            activeBlendDuration = Mathf.Max(0.01f, blendDuration);
            blendStartPosition = targetCamera.transform.position;
            blendStartRotation = targetCamera.transform.rotation;
            blendStartFov = targetCamera.fieldOfView;
            blendTargetPosition = targetPosition;
            blendTargetRotation = targetRotation;
            blendTargetFov = targetFov;
        }

        private void ApplyBlend()
        {
            var t = Mathf.Clamp01((Time.time - blendStartTime) / activeBlendDuration);
            var eased = t * t * (3f - 2f * t);
            targetCamera.transform.position = Vector3.Lerp(blendStartPosition, blendTargetPosition, eased);
            targetCamera.transform.rotation = Quaternion.Slerp(blendStartRotation, blendTargetRotation, eased);
            targetCamera.fieldOfView = Mathf.Lerp(blendStartFov, blendTargetFov, eased);

            if (t >= 1f)
            {
                isBlending = false;
            }
        }

        private void StartOrbit(ShotDef shot)
        {
            isOrbiting = true;
            orbitStartTime = Time.time;
            orbitDuration = shot.OrbitDuration;
            orbitArcDegrees = shot.OrbitDegrees;
            orbitCenter = defaultTarget != null ? defaultTarget.position : Vector3.zero;
            orbitRadius = shot.Distance;
            var dir = (targetCamera.transform.position - orbitCenter).normalized;
            dir.y = 0f;
            orbitStartDir = dir.normalized;
        }

        private void ApplyOrbit()
        {
            var t = Mathf.Clamp01((Time.time - orbitStartTime) / orbitDuration);
            var angle = t * orbitArcDegrees * Mathf.Deg2Rad;

            var dir = orbitStartDir;

            var right = Vector3.Cross(dir, Vector3.up).normalized;
            var orbitPos = orbitCenter + right * Mathf.Sin(angle) * orbitRadius + dir * Mathf.Cos(angle) * orbitRadius;
            orbitPos.y = targetCamera.transform.position.y;

            targetCamera.transform.position = orbitPos;
            targetCamera.transform.LookAt(orbitCenter);

            if (t >= 1f)
            {
                isOrbiting = false;
            }
        }

        private void StartCrane(ShotDef shot, Vector3 startPos)
        {
            isCraning = true;
            craneStartTime = Time.time;
            craneDuration = shot.CraneDuration;
            craneStartPosition = startPos;
            craneStartHeight = startPos.y;
            craneEndHeight = startPos.y + 1f;
            craneEndPosition = startPos + new Vector3(0f, 1f, -1.5f);
        }

        private void ApplyCrane()
        {
            var t = Mathf.Clamp01((Time.time - craneStartTime) / craneDuration);
            var eased = 1f - Mathf.Pow(1f - t, 3f);

            var pos = Vector3.Lerp(craneStartPosition, craneEndPosition, eased);
            targetCamera.transform.position = pos;

            if (defaultTarget != null)
            {
                targetCamera.transform.LookAt(defaultTarget.position);
            }

            if (t >= 1f)
            {
                isCraning = false;
            }
        }

        private void StartCrashZoom(ShotDef shot)
        {
            isCrashZooming = true;
            crashZoomStartTime = Time.time;
            crashZoomDuration = shot.CrashZoomDuration;
            crashZoomStartDist = shot.Distance;
            crashZoomEndDist = shot.Distance - shot.CrashZoomDist;
        }

        private void ApplyCrashZoom()
        {
            var t = Mathf.Clamp01((Time.time - crashZoomStartTime) / crashZoomDuration);
            var dist = Mathf.Lerp(crashZoomStartDist, crashZoomEndDist, t * t);

            if (defaultTarget != null)
            {
                var dir = (targetCamera.transform.position - defaultTarget.position).normalized;
                targetCamera.transform.position = defaultTarget.position + dir * dist;
                targetCamera.transform.LookAt(defaultTarget.position);
            }

            if (t >= 1f)
            {
                isCrashZooming = false;
            }
        }

        private void ApplyShake()
        {
            shakeTimer += Time.deltaTime;
            var decay = Mathf.Exp(-shakeTimer * 6f);
            var intensity = shakeAmplitude * decay;

            if (intensity < 0.001f || shakeTimer >= shakeDuration)
            {
                isShaking = false;
                return;
            }

            var offset = new Vector3(
                (Mathf.PerlinNoise(Time.time * 40f, 0f) - 0.5f) * 2f * intensity,
                (Mathf.PerlinNoise(0f, Time.time * 40f) - 0.5f) * 2f * intensity * 0.5f,
                0f
            );

            targetCamera.transform.position += offset;
        }

        private void ResetMotionFlags()
        {
            isShaking = false;
            isOrbiting = false;
            isCraning = false;
            isCrashZooming = false;
            isBlending = false;
            isDollyActive = false;
            shakeTimer = 0f;
        }

        private void OnLuckySignature(LuckySignatureTriggeredEvent evt)
        {
            ApplyLuckySignature();
        }

        private void OnSequencerLuckySignature(SequencerLuckyTriggeredEvent evt)
        {
            ApplyLuckySignature();
        }

        private void SubscribeLuckySignature()
        {
            if (eventBus == null || luckySignatureSubscribed)
            {
                return;
            }

            eventBus.Subscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
            eventBus.Subscribe<SequencerLuckyTriggeredEvent>(OnSequencerLuckySignature);
            luckySignatureSubscribed = true;
        }

        private void UnsubscribeLuckySignature()
        {
            if (eventBus == null || !luckySignatureSubscribed)
            {
                return;
            }

            eventBus.Unsubscribe<LuckySignatureTriggeredEvent>(OnLuckySignature);
            eventBus.Unsubscribe<SequencerLuckyTriggeredEvent>(OnSequencerLuckySignature);
            luckySignatureSubscribed = false;
        }

        private sealed class ShotDef
        {
            public float Distance;
            public float Height;
            public float Fov;
            public float PushAmount;
            public bool Cut;
            public bool LookAtTarget;
            public float HandheldIntensity;
            public float ShakeDuration;
            public float ShakeAmplitude;
            public float OrbitDegrees;
            public float OrbitDuration;
            public float CraneDuration;
            public float CrashZoomDist;
            public float CrashZoomDuration;

            public ShotDef(float distance, float height, float fov, float push = 0f,
                bool cut = false, bool lookAtTarget = false, float handheld = 0f,
                float shakeDuration = 0f, float shakeAmplitude = 0f,
                float orbitDegrees = 0f, float orbitDuration = 0f,
                float craneUpDuration = 0f, float crashZoomDist = 0f, float crashZoomDuration = 0f)
            {
                Distance = distance;
                Height = height;
                Fov = fov;
                PushAmount = push;
                Cut = cut;
                LookAtTarget = lookAtTarget;
                HandheldIntensity = handheld;
                ShakeDuration = shakeDuration;
                ShakeAmplitude = shakeAmplitude;
                OrbitDegrees = orbitDegrees;
                OrbitDuration = orbitDuration;
                CraneDuration = craneUpDuration;
                CrashZoomDist = crashZoomDist;
                CrashZoomDuration = crashZoomDuration;
            }
        }
    }
}
