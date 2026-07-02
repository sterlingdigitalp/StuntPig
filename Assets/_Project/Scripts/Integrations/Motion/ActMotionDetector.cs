using StuntPig.Contracts.Motion;
using StuntPig.Core.Sequencer;
using UnityEngine;

namespace StuntPig.Integrations.Motion
{
    internal sealed class ActMotionDetector
    {
        private readonly ActMotionGate _gate;
        private readonly ActMotionThresholds _thresholds;

        private float _steadyElapsed;
        private float _gestureElapsed;
        private float _peakAcceleration;
        private float _accumulatedRollMotion;
        private float _accumulatedGyroZ;
        private float _wrongMotionCooldown;
        private int _pumpBeatCount;
        private float _lastPumpBeatTime;
        private float _lastPumpRollSign;

        public ActMotionDetector(ActMotionGate gate)
        {
            _gate = gate;
            _thresholds = gate.Thresholds;
        }

        public void ResetTracking()
        {
            _steadyElapsed = 0f;
            _gestureElapsed = 0f;
            _peakAcceleration = 0f;
            _accumulatedRollMotion = 0f;
            _accumulatedGyroZ = 0f;
            _pumpBeatCount = 0;
            _lastPumpBeatTime = 0f;
            _lastPumpRollSign = 0f;
        }

        public MotionSensorSnapshot BuildSnapshot(
            Vector3 filteredAcceleration,
            Vector3 gyroRotationRate,
            bool gyroAvailable,
            bool isCalibrated)
        {
            var roll = Mathf.Atan2(filteredAcceleration.x, -filteredAcceleration.y) * Mathf.Rad2Deg;
            var pitch = Mathf.Atan2(filteredAcceleration.z, -filteredAcceleration.y) * Mathf.Rad2Deg;
            return new MotionSensorSnapshot(
                filteredAcceleration,
                gyroRotationRate,
                roll,
                pitch,
                gyroAvailable,
                isCalibrated);
        }

        public void TickWrongMotionCooldown(float deltaTime)
        {
            if (_wrongMotionCooldown > 0f)
            {
                _wrongMotionCooldown -= deltaTime;
            }
        }

        public bool TryEmitWrongMotion(
            ActMotionContext context,
            MotionSensorSnapshot snapshot,
            out MotionRejectionData rejection)
        {
            rejection = default;
            if (_wrongMotionCooldown > 0f || _gate.SuppressesPlayerFeedback(context))
            {
                return false;
            }

            var detected = _gate.ClassifyMotion(snapshot);
            if (!_gate.TryCreateRejection(context, detected, string.Empty, out rejection))
            {
                return false;
            }

            _wrongMotionCooldown = _thresholds.WrongMotionCooldownSeconds;
            return true;
        }

        public bool TryAdvanceActGesture(
            ActMotionContext context,
            MotionSensorSnapshot snapshot,
            float deltaTime,
            MotionGestureState gestureState,
            out float progress,
            out StuntMotionType detectedMotion,
            out string feedbackId)
        {
            progress = 0f;
            detectedMotion = StuntMotionType.None;
            feedbackId = string.Empty;

            if (!_gate.RequiresMotionInput(context.ExpectedMotion))
            {
                return false;
            }

            detectedMotion = context.ExpectedMotion;

            switch (context.ExpectedMotion)
            {
                case StuntMotionType.Hold:
                    return TryAdvanceHold(snapshot, deltaTime, gestureState, out progress);
                case StuntMotionType.Pump:
                    return TryAdvancePump(snapshot, deltaTime, gestureState, out progress);
                case StuntMotionType.Pop:
                    return TryAdvancePop(snapshot, deltaTime, gestureState, out progress, out feedbackId);
                case StuntMotionType.WristRoll:
                    return TryAdvanceWristRoll(snapshot, deltaTime, gestureState, out progress, out feedbackId);
                case StuntMotionType.Absorb:
                    return TryAdvanceAbsorb(snapshot, deltaTime, gestureState, out progress, out feedbackId);
                default:
                    return false;
            }
        }

        private bool TryAdvanceHold(MotionSensorSnapshot snapshot, float deltaTime, MotionGestureState state, out float progress)
        {
            progress = 0f;
            if (snapshot.AccelerationMagnitude <= _thresholds.HoldSteadyMaxG)
            {
                _steadyElapsed += deltaTime;
            }
            else
            {
                _steadyElapsed = 0f;
            }

            progress = Mathf.Clamp01(_steadyElapsed / _thresholds.HoldMinDurationSeconds);
            if (state == MotionGestureState.Idle)
            {
                return _steadyElapsed > 0.05f;
            }

            return progress >= 1f;
        }

        private bool TryAdvancePump(MotionSensorSnapshot snapshot, float deltaTime, MotionGestureState state, out float progress)
        {
            progress = 0f;
            if (Mathf.Abs(snapshot.RollDegrees) >= _thresholds.PumpMinTiltDegrees)
            {
                var sign = Mathf.Sign(snapshot.RollDegrees);
                if (_lastPumpRollSign != 0f && sign != _lastPumpRollSign
                    && Time.time - _lastPumpBeatTime >= _thresholds.PumpBeatMinSeconds)
                {
                    _pumpBeatCount++;
                    _lastPumpBeatTime = Time.time;
                }

                _lastPumpRollSign = sign;
            }

            progress = Mathf.Clamp01(_pumpBeatCount / 2f);
            if (state == MotionGestureState.Idle)
            {
                return _pumpBeatCount > 0 || Mathf.Abs(snapshot.RollDegrees) >= _thresholds.PumpMinTiltDegrees;
            }

            _gestureElapsed += deltaTime;
            return _pumpBeatCount >= 2 || _gestureElapsed >= Mathf.Max(0.8f, contextPumpDuration(state));
        }

        private static float contextPumpDuration(MotionGestureState state)
        {
            return state == MotionGestureState.Tracking ? 1.2f : 0.8f;
        }

        private bool TryAdvancePop(
            MotionSensorSnapshot snapshot,
            float deltaTime,
            MotionGestureState state,
            out float progress,
            out string feedbackId)
        {
            progress = 0f;
            feedbackId = string.Empty;
            _gestureElapsed += deltaTime;
            _peakAcceleration = Mathf.Max(_peakAcceleration, snapshot.AccelerationMagnitude);

            if (state == MotionGestureState.Idle)
            {
                return snapshot.AccelerationMagnitude >= _thresholds.PopStartAccelerationG;
            }

            progress = Mathf.Clamp01(_peakAcceleration / _thresholds.PopCompleteAccelerationG);
            if (_peakAcceleration < _thresholds.PopCompleteAccelerationG && _gestureElapsed > _thresholds.PopMaxDurationSeconds)
            {
                feedbackId = "too_weak";
                return true;
            }

            return _gestureElapsed >= _thresholds.PopMinDurationSeconds
                && _peakAcceleration >= _thresholds.PopCompleteAccelerationG;
        }

        private bool TryAdvanceWristRoll(
            MotionSensorSnapshot snapshot,
            float deltaTime,
            MotionGestureState state,
            out float progress,
            out string feedbackId)
        {
            progress = 0f;
            feedbackId = string.Empty;
            _gestureElapsed += deltaTime;
            _accumulatedGyroZ += Mathf.Abs(snapshot.GyroRotationRate.z) * deltaTime;
            _peakAcceleration = Mathf.Max(_peakAcceleration, snapshot.AccelerationMagnitude);

            if (state == MotionGestureState.Idle)
            {
                return snapshot.GyroMagnitude >= _thresholds.WristRollStartGyroRadPerSecond;
            }

            progress = Mathf.Clamp01(_accumulatedGyroZ / _thresholds.WristRollCompleteRadians);
            if (_gestureElapsed > _thresholds.WristRollMaxDurationSeconds && progress < 1f)
            {
                feedbackId = "too_slow";
                return true;
            }

            return _gestureElapsed >= _thresholds.WristRollMinDurationSeconds
                && _accumulatedGyroZ >= _thresholds.WristRollCompleteRadians;
        }

        private bool TryAdvanceAbsorb(
            MotionSensorSnapshot snapshot,
            float deltaTime,
            MotionGestureState state,
            out float progress,
            out string feedbackId)
        {
            progress = 0f;
            feedbackId = string.Empty;
            _gestureElapsed += deltaTime;

            if (state == MotionGestureState.Idle)
            {
                return snapshot.PitchDegrees <= -_thresholds.AbsorbDipAccelerationG * 10f
                    || snapshot.FilteredAcceleration.y <= -_thresholds.AbsorbDipAccelerationG;
            }

            var dip = Mathf.Max(0f, -snapshot.FilteredAcceleration.y);
            progress = Mathf.Clamp01(dip / _thresholds.AbsorbDipAccelerationG);
            if (_gestureElapsed > _thresholds.AbsorbMaxDurationSeconds && progress < 0.5f)
            {
                feedbackId = "too_weak";
                return true;
            }

            return _gestureElapsed >= _thresholds.AbsorbMinDurationSeconds && progress >= 0.75f;
        }

        public void BeginGestureTracking()
        {
            _gestureElapsed = 0f;
            _peakAcceleration = 0f;
            _accumulatedGyroZ = 0f;
        }
    }
}