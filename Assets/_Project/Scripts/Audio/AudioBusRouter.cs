using System.Collections.Generic;
using StuntPig.Contracts.Audio;
using UnityEngine;

namespace StuntPig.Audio
{
    /// <summary>
    /// Routes playback to grouped AudioSources per mixer bus.
    /// </summary>
    public sealed class AudioBusRouter
    {
        private readonly Transform root;
        private readonly Dictionary<AudioBusType, AudioSource> busSources = new();
        private readonly Dictionary<AudioBusType, float> busVolumes = new();
        private bool isMuted;

        public AudioBusRouter(Transform audioRoot)
        {
            root = audioRoot;
            foreach (AudioBusType bus in System.Enum.GetValues(typeof(AudioBusType)))
            {
                busVolumes[bus] = bus == AudioBusType.Master ? 1f : 0.85f;
            }

            EnsureBus(AudioBusType.Music, loop: true);
            EnsureBus(AudioBusType.Sfx, loop: false);
            EnsureBus(AudioBusType.Pig, loop: false);
            EnsureBus(AudioBusType.Ui, loop: false);
        }

        public bool IsMuted => isMuted;

        public float GetBusVolume(AudioBusType bus)
        {
            return busVolumes.TryGetValue(bus, out var volume) ? volume : 1f;
        }

        public void SetBusVolume(AudioBusType bus, float volume)
        {
            busVolumes[bus] = Mathf.Clamp01(volume);
            ApplyVolumes();
        }

        public void SetMuted(bool muted)
        {
            isMuted = muted;
            ApplyVolumes();
        }

        public void PlayOneShot(AudioBusType bus, AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || isMuted)
            {
                return;
            }

            var source = EnsureBus(bus, bus == AudioBusType.Music);
            source.PlayOneShot(clip, Mathf.Clamp01(volumeScale) * GetEffectiveBusVolume(bus));
        }

        public void PlayLoop(AudioBusType bus, AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || isMuted)
            {
                return;
            }

            var source = EnsureBus(bus, true);
            source.clip = clip;
            source.loop = true;
            source.volume = Mathf.Clamp01(volumeScale) * GetEffectiveBusVolume(bus);
            if (!source.isPlaying)
            {
                source.Play();
            }
        }

        public void StopBus(AudioBusType bus)
        {
            if (busSources.TryGetValue(bus, out var source) && source != null)
            {
                source.Stop();
            }
        }

        public void SetMusicIntensity(float normalizedIntensity)
        {
            if (busSources.TryGetValue(AudioBusType.Music, out var source) && source != null)
            {
                source.volume = Mathf.Lerp(0.05f, 0.22f, Mathf.Clamp01(normalizedIntensity)) *
                    GetEffectiveBusVolume(AudioBusType.Music);
            }
        }

        private AudioSource EnsureBus(AudioBusType bus, bool loop)
        {
            if (busSources.TryGetValue(bus, out var existing) && existing != null)
            {
                return existing;
            }

            if (bus == AudioBusType.Master)
            {
                return null;
            }

            var child = new GameObject($"AudioBus_{bus}");
            child.transform.SetParent(root, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            busSources[bus] = source;
            ApplyVolumes();
            return source;
        }

        private float GetEffectiveBusVolume(AudioBusType bus)
        {
            if (bus == AudioBusType.Master)
            {
                return GetBusVolume(AudioBusType.Master);
            }

            return GetBusVolume(AudioBusType.Master) * GetBusVolume(bus);
        }

        private void ApplyVolumes()
        {
            foreach (var pair in busSources)
            {
                if (pair.Value == null)
                {
                    continue;
                }

                pair.Value.mute = isMuted;
                if (pair.Value.isPlaying && pair.Value.loop)
                {
                    pair.Value.volume = GetEffectiveBusVolume(pair.Key);
                }
            }
        }
    }
}