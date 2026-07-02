using StuntPig.Contracts.Audio;
using UnityEngine;

namespace StuntPig.Audio
{
    public sealed class PigSoundLibrary
    {
        public AudioClip PlayVocal(PigVocalType vocal)
        {
            return vocal switch
            {
                PigVocalType.Happy => ProceduralClipFactory.CreateOink("vocal_happy", 260f, 0.18f),
                PigVocalType.Worried => ProceduralClipFactory.CreateOink("vocal_worried", 220f, 0.22f),
                PigVocalType.Scared => ProceduralClipFactory.CreateSweep("vocal_scared", 420f, 180f, 0.2f, 0.28f),
                PigVocalType.Exhausted => ProceduralClipFactory.CreateTone("vocal_exhausted", 140f, 0.35f, 0.2f),
                PigVocalType.Surprised => ProceduralClipFactory.CreateTone("vocal_surprised", 520f, 0.12f, 0.3f),
                PigVocalType.Victory => ProceduralClipFactory.CreateSweep("vocal_victory", 260f, 520f, 0.35f, 0.32f),
                PigVocalType.Crash => ProceduralClipFactory.CreateNoiseBurst("vocal_crash", 0.18f, 0.35f),
                _ => ProceduralClipFactory.CreateOink("vocal_default", 240f, 0.16f)
            };
        }

        public AudioClip StuntLaunch => ProceduralClipFactory.CreateSweep("sfx_launch", 320f, 120f, 0.18f, 0.35f);
        public AudioClip InputTick => ProceduralClipFactory.CreateTone("sfx_tick", 760f, 0.04f, 0.22f);
        public AudioClip Impact => ProceduralClipFactory.CreateTone("sfx_impact", 180f, 0.1f, 0.35f, ProceduralClipFactory.WaveShape.Triangle);
        public AudioClip Crash => ProceduralClipFactory.CreateNoiseBurst("sfx_crash", 0.14f, 0.4f);
        public AudioClip Bounce => ProceduralClipFactory.CreateSweep("sfx_bounce", 180f, 420f, 0.16f, 0.3f);
        public AudioClip SuccessSting => ProceduralClipFactory.CreateSweep("sfx_success", 300f, 620f, 0.28f, 0.38f);
        public AudioClip FailSting => ProceduralClipFactory.CreateSweep("sfx_fail", 220f, 90f, 0.24f, 0.34f);
        public AudioClip LuckySting => ProceduralClipFactory.CreateSweep("sfx_lucky", 500f, 260f, 0.22f, 0.32f);
        public AudioClip ReadyChime => ProceduralClipFactory.CreateTone("sfx_ready", 640f, 0.12f, 0.24f);
        public AudioClip ReadyPop => ProceduralClipFactory.CreateTone("sfx_pop", 520f, 0.08f, 0.2f);
        public AudioClip RecoveryExhale => ProceduralClipFactory.CreateSweep("sfx_exhale", 260f, 120f, 0.2f, 0.18f);
        public AudioClip TimerReduce => ProceduralClipFactory.CreateTone("sfx_reduce", 420f, 0.06f, 0.16f);
        public AudioClip StuntLoopTick => ProceduralClipFactory.CreateTone("sfx_loop", 240f, 0.05f, 0.08f);
    }
}