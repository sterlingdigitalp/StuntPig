using System;
using StuntPig.Core.Sequencer;

namespace StuntPig.Integrations.Motion
{
    [Serializable]
    public sealed class ActMotionThresholds
    {
        public float HoldSteadyMaxG = 0.18f;
        public float HoldMinDurationSeconds = 0.45f;

        public float PumpMinTiltDegrees = 8f;
        public float PumpBeatMinSeconds = 0.25f;

        public float PopStartAccelerationG = 0.55f;
        public float PopCompleteAccelerationG = 0.95f;
        public float PopMinDurationSeconds = 0.05f;
        public float PopMaxDurationSeconds = 0.45f;

        public float WristRollStartGyroRadPerSecond = 2.2f;
        public float WristRollCompleteRadians = 1.8f;
        public float WristRollMinDurationSeconds = 0.08f;
        public float WristRollMaxDurationSeconds = 1.0f;

        public float AbsorbDipAccelerationG = 0.35f;
        public float AbsorbMinDurationSeconds = 0.08f;
        public float AbsorbMaxDurationSeconds = 0.9f;

        public float WrongMotionConfidenceThreshold = 0.45f;
        public float WrongMotionCooldownSeconds = 0.6f;

        public static ActMotionThresholds CreateDefault() => new ActMotionThresholds();
    }
}