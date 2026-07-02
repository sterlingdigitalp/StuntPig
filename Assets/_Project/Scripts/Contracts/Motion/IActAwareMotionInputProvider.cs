using StuntPig.Core.Sequencer;

namespace StuntPig.Contracts.Motion
{
    public interface IActAwareMotionInputProvider : IMotionInputProvider
    {
        event System.Action<MotionRejectionData> MotionRejected;

        ActMotionContext ActContext { get; }
        bool UsesLegacyDetection { get; }
        bool UsesActAwareDetection { get; }

        void SetActMotionContext(ActMotionContext context);
        MotionSensorSnapshot GetSensorSnapshot();
    }
}