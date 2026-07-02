using StuntPig.Contracts.Motion;
using StuntPig.Core.Sequencer;

namespace StuntPig.Integrations.Motion
{
    public sealed class ActMotionGate
    {
        private readonly ActMotionThresholds _thresholds;

        public ActMotionGate(ActMotionThresholds thresholds = null)
        {
            _thresholds = thresholds ?? ActMotionThresholds.CreateDefault();
        }

        public ActMotionThresholds Thresholds => _thresholds;

        public bool RequiresMotionInput(StuntMotionType motion)
        {
            return motion != StuntMotionType.None
                && motion != StuntMotionType.Placeholder
                && motion != StuntMotionType.Celebrate;
        }

        public bool SuppressesPlayerFeedback(ActMotionContext context)
        {
            return !context.SequencerEnabled || context.SuppressPlayerFeedback || context.IsPlaceholder;
        }

        public StuntMotionType ClassifyMotion(MotionSensorSnapshot snapshot)
        {
            if (!snapshot.IsCalibrated)
            {
                return StuntMotionType.None;
            }

            var accel = snapshot.AccelerationMagnitude;
            var gyro = snapshot.GyroMagnitude;
            var roll = snapshot.RollDegrees;
            var pitch = snapshot.PitchDegrees;

            if (gyro >= _thresholds.WristRollStartGyroRadPerSecond && System.Math.Abs(snapshot.GyroRotationRate.z) > 1.2f)
            {
                return StuntMotionType.WristRoll;
            }

            if (accel >= _thresholds.PopStartAccelerationG && pitch > 4f)
            {
                return StuntMotionType.Pop;
            }

            if (pitch <= -_thresholds.AbsorbDipAccelerationG)
            {
                return StuntMotionType.Absorb;
            }

            if (System.Math.Abs(roll) >= _thresholds.PumpMinTiltDegrees)
            {
                return snapshot.RollDegrees < 0f ? StuntMotionType.LeanLeft : StuntMotionType.LeanRight;
            }

            if (accel <= _thresholds.HoldSteadyMaxG)
            {
                return StuntMotionType.Hold;
            }

            return StuntMotionType.None;
        }

        public bool IsWrongMotion(ActMotionContext context, StuntMotionType detected)
        {
            if (!context.SequencerEnabled || !RequiresMotionInput(context.ExpectedMotion))
            {
                return false;
            }

            if (detected == StuntMotionType.None || detected == context.ExpectedMotion)
            {
                return false;
            }

            if (context.ExpectedMotion == StuntMotionType.Pump
                && (detected == StuntMotionType.LeanLeft || detected == StuntMotionType.LeanRight))
            {
                return false;
            }

            return true;
        }

        public bool TryCreateRejection(
            ActMotionContext context,
            StuntMotionType detected,
            string feedbackId,
            out MotionRejectionData rejection)
        {
            rejection = default;

            if (SuppressesPlayerFeedback(context) || detected == StuntMotionType.None)
            {
                return false;
            }

            if (!IsWrongMotion(context, detected))
            {
                return false;
            }

            var message = GetPlayerMessage(context.ExpectedMotion, detected, feedbackId);
            rejection = new MotionRejectionData(
                context.ActIndex,
                context.ExpectedMotion,
                detected,
                feedbackId,
                message);
            return true;
        }

        public string GetPlayerMessage(StuntMotionType expected, StuntMotionType detected, string feedbackId)
        {
            if (!string.IsNullOrEmpty(feedbackId))
            {
                return feedbackId switch
                {
                    "too_weak" => GetExpectedHint(expected, "harder"),
                    "too_slow" => GetExpectedHint(expected, "faster"),
                    "wrong_direction" => GetExpectedHint(expected, "direction"),
                    "hold_steady" => "Hold steady — keep the phone level.",
                    "timed_out" => GetExpectedHint(expected, "timed_out"),
                    _ => GetExpectedHint(expected, "default")
                };
            }

            return expected switch
            {
                StuntMotionType.Hold when detected == StuntMotionType.Pop => "Hold steady — don't pop yet.",
                StuntMotionType.Pump when detected == StuntMotionType.Pop => "Pump left and right — save the pop for launch.",
                StuntMotionType.Pop when detected == StuntMotionType.Hold => "Pop harder — sharp upward flick.",
                StuntMotionType.Pop when detected == StuntMotionType.WristRoll => "Pop first — flick the board up before the roll.",
                StuntMotionType.WristRoll when detected == StuntMotionType.Pop => "Roll your wrist — not another pop.",
                StuntMotionType.Absorb when detected == StuntMotionType.Pop => "Dip on landing — absorb the impact.",
                _ => GetExpectedHint(expected, "default")
            };
        }

        private static string GetExpectedHint(StuntMotionType expected, string kind)
        {
            return (expected, kind) switch
            {
                (StuntMotionType.Hold, _) => "Hold steady — keep the phone level.",
                (StuntMotionType.Pump, "direction") => "Pump left, then right — carve like a skateboard.",
                (StuntMotionType.Pump, _) => "Pump with rhythm — bigger lean left and right.",
                (StuntMotionType.Pop, "harder") => "Pop harder — sharp upward flick.",
                (StuntMotionType.Pop, _) => "Pop now — quick upward snap.",
                (StuntMotionType.WristRoll, _) => "Roll your wrist — flip the board.",
                (StuntMotionType.Absorb, _) => "Dip on landing — bend your knees through the phone.",
                (StuntMotionType.Celebrate, _) => "Celebrate — ride it out.",
                _ => "Wrong motion for this beat."
            };
        }
    }
}