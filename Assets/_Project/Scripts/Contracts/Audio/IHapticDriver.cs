namespace StuntPig.Contracts.Audio
{
    public interface IHapticDriver
    {
        bool IsSupported { get; }
        void Play(HapticIntensity intensity);
    }
}