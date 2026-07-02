using StuntPig.Contracts.Animation;
using UnityEngine;

namespace StuntPig.Audio
{
    /// <summary>
    /// Music layer framework without a shipped soundtrack.
    /// Supports ambient gameplay, menu, and intensity layers for future content.
    /// </summary>
    public sealed class MusicDirector
    {
        private readonly AudioBusRouter router;
        private AudioClip ambientLoop;
        private AudioClip menuLoop;
        private AudioClip intensityLayer;
        private MusicLayerState currentState = MusicLayerState.Silent;

        public MusicDirector(AudioBusRouter router)
        {
            this.router = router;
            ambientLoop = ProceduralClipFactory.CreateTone("music_ambient", 110f, 2f, 0.08f);
            menuLoop = ProceduralClipFactory.CreateTone("music_menu", 180f, 2f, 0.06f, ProceduralClipFactory.WaveShape.Triangle);
            intensityLayer = ProceduralClipFactory.CreateSweep("music_intensity", 140f, 220f, 1.2f, 0.05f);
        }

        public MusicLayerState CurrentState => currentState;

        public void SetState(MusicLayerState state, float intensity = 0f)
        {
            currentState = state;
            switch (state)
            {
                case MusicLayerState.Silent:
                    router.StopBus(Contracts.Audio.AudioBusType.Music);
                    break;
                case MusicLayerState.Menu:
                    router.PlayLoop(Contracts.Audio.AudioBusType.Music, menuLoop, 0.35f);
                    break;
                case MusicLayerState.Ambient:
                    router.PlayLoop(Contracts.Audio.AudioBusType.Music, ambientLoop, 0.4f);
                    router.SetMusicIntensity(intensity);
                    break;
                case MusicLayerState.Intensity:
                    router.PlayLoop(Contracts.Audio.AudioBusType.Music, intensityLayer, 0.25f + intensity * 0.35f);
                    break;
            }
        }

        public void OnPhaseChanged(PigAnimationPhase phase)
        {
            switch (phase)
            {
                case PigAnimationPhase.Idle:
                case PigAnimationPhase.Ready:
                    SetState(MusicLayerState.Ambient, 0.2f);
                    break;
                case PigAnimationPhase.StuntStart:
                case PigAnimationPhase.StuntLoop:
                    SetState(MusicLayerState.Intensity, 0.8f);
                    break;
                case PigAnimationPhase.Recovery:
                    SetState(MusicLayerState.Ambient, 0.15f);
                    break;
                default:
                    SetState(MusicLayerState.Ambient, 0.35f);
                    break;
            }
        }

        public void OnActEntered(int actIndex)
        {
            var (state, intensity) = actIndex switch
            {
                0 => (MusicLayerState.Ambient, 0.15f),
                1 => (MusicLayerState.Intensity, 0.4f),
                2 => (MusicLayerState.Intensity, 0.5f),
                3 => (MusicLayerState.Intensity, 0.7f),
                4 => (MusicLayerState.Ambient, 0.3f),
                5 => (MusicLayerState.Intensity, 0.9f),
                6 => (MusicLayerState.Intensity, 1.0f),
                7 => (MusicLayerState.Intensity, 0.7f),
                8 => (MusicLayerState.Ambient, 0.5f),
                9 => (MusicLayerState.Intensity, 0.85f),
                10 => (MusicLayerState.Intensity, 0.6f),
                _ => (MusicLayerState.Intensity, 0.5f)
            };
            SetState(state, intensity);
        }
    }

    public enum MusicLayerState
    {
        Silent,
        Menu,
        Ambient,
        Intensity
    }
}