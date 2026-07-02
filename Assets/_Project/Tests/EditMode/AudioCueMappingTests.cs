#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using StuntPig.Audio;
using StuntPig.Contracts.Audio;

namespace StuntPig.Tests.EditMode
{
    public sealed class AudioCueMappingTests
    {
        [Test]
        public void ProceduralClips_AreCached()
        {
            var first = ProceduralClipFactory.CreateTone("test_tone", 440f, 0.1f);
            var second = ProceduralClipFactory.CreateTone("test_tone", 440f, 0.1f);
            Assert.AreSame(first, second);
        }

        [Test]
        public void PigSoundLibrary_ProvidesVocalClips()
        {
            var library = new PigSoundLibrary();
            Assert.IsNotNull(library.PlayVocal(PigVocalType.Victory));
            Assert.IsNotNull(library.PlayVocal(PigVocalType.Crash));
        }

        [Test]
        public void AudioCueLog_TracksLastCue()
        {
            var log = new AudioCueLog();
            log.Add("cue_a");
            log.Add("cue_b");
            Assert.AreEqual("cue_b", log.LastCue);
        }
    }
}
#endif