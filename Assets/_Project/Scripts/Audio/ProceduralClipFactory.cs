using System.Collections.Generic;
using UnityEngine;

namespace StuntPig.Audio
{
    /// <summary>
    /// Generates and caches lightweight placeholder audio clips at runtime.
    /// </summary>
    public static class ProceduralClipFactory
    {
        private static readonly Dictionary<string, AudioClip> Cache = new();

        public static AudioClip GetOrCreate(string id, System.Func<AudioClip> factory)
        {
            if (Cache.TryGetValue(id, out var cached) && cached != null)
            {
                return cached;
            }

            var clip = factory();
            Cache[id] = clip;
            return clip;
        }

        public static AudioClip CreateTone(string id, float frequency, float duration, float volume = 0.35f, WaveShape shape = WaveShape.Sine)
        {
            return GetOrCreate(id, () => BuildWave(frequency, duration, volume, shape));
        }

        public static AudioClip CreateNoiseBurst(string id, float duration, float volume = 0.25f)
        {
            return GetOrCreate(id, () =>
            {
                var sampleRate = 44100;
                var sampleCount = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
                var samples = new float[sampleCount];
                for (var i = 0; i < sampleCount; i++)
                {
                    var envelope = 1f - i / (float)sampleCount;
                    samples[i] = (Random.value * 2f - 1f) * envelope * volume;
                }

                return BuildClip($"noise_{id}", samples, sampleRate);
            });
        }

        public static AudioClip CreateSweep(string id, float startHz, float endHz, float duration, float volume = 0.3f)
        {
            return GetOrCreate(id, () =>
            {
                var sampleRate = 44100;
                var sampleCount = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
                var samples = new float[sampleCount];
                for (var i = 0; i < sampleCount; i++)
                {
                    var t = i / (float)sampleCount;
                    var freq = Mathf.Lerp(startHz, endHz, t);
                    var envelope = Mathf.Sin(t * Mathf.PI);
                    samples[i] = SampleWave(freq, i / (float)sampleRate, WaveShape.Sine) * envelope * volume;
                }

                return BuildClip($"sweep_{id}", samples, sampleRate);
            });
        }

        public static AudioClip CreateOink(string id, float baseHz, float duration)
        {
            return GetOrCreate(id, () =>
            {
                var sampleRate = 44100;
                var sampleCount = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
                var samples = new float[sampleCount];
                for (var i = 0; i < sampleCount; i++)
                {
                    var t = i / (float)sampleRate;
                    var envelope = Mathf.Exp(-t * 8f);
                    var freq = baseHz + Mathf.Sin(t * 40f) * 40f;
                    samples[i] = SampleWave(freq, t, WaveShape.Square) * envelope * 0.22f;
                }

                return BuildClip($"oink_{id}", samples, sampleRate);
            });
        }

        private static AudioClip BuildWave(float frequency, float duration, float volume, WaveShape shape)
        {
            var sampleRate = 44100;
            var sampleCount = Mathf.Max(1, Mathf.RoundToInt(duration * sampleRate));
            var samples = new float[sampleCount];
            for (var i = 0; i < sampleCount; i++)
            {
                var t = i / (float)sampleRate;
                var envelope = Mathf.Min(1f, t * 40f) * Mathf.Min(1f, (duration - t) * 40f);
                samples[i] = SampleWave(frequency, t, shape) * envelope * volume;
            }

            return BuildClip($"wave_{frequency}_{shape}", samples, sampleRate);
        }

        private static float SampleWave(float frequency, float time, WaveShape shape)
        {
            var phase = frequency * time * Mathf.PI * 2f;
            return shape switch
            {
                WaveShape.Square => Mathf.Sign(Mathf.Sin(phase)) * 0.7f,
                WaveShape.Triangle => Mathf.PingPong(phase, 1f) * 2f - 1f,
                _ => Mathf.Sin(phase)
            };
        }

        private static AudioClip BuildClip(string name, float[] samples, int sampleRate)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        public enum WaveShape
        {
            Sine,
            Square,
            Triangle
        }
    }
}