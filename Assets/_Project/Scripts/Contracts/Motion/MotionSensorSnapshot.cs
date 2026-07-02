using UnityEngine;

namespace StuntPig.Contracts.Motion
{
    public readonly struct MotionSensorSnapshot
    {
        public Vector3 FilteredAcceleration { get; }
        public Vector3 GyroRotationRate { get; }
        public float AccelerationMagnitude { get; }
        public float GyroMagnitude { get; }
        public float RollDegrees { get; }
        public float PitchDegrees { get; }
        public bool GyroAvailable { get; }
        public bool IsCalibrated { get; }

        public MotionSensorSnapshot(
            Vector3 filteredAcceleration,
            Vector3 gyroRotationRate,
            float rollDegrees,
            float pitchDegrees,
            bool gyroAvailable,
            bool isCalibrated)
        {
            FilteredAcceleration = filteredAcceleration;
            GyroRotationRate = gyroRotationRate;
            AccelerationMagnitude = filteredAcceleration.magnitude;
            GyroMagnitude = gyroRotationRate.magnitude;
            RollDegrees = rollDegrees;
            PitchDegrees = pitchDegrees;
            GyroAvailable = gyroAvailable;
            IsCalibrated = isCalibrated;
        }
    }
}