using StuntPig.Contracts.Audio;
using UnityEngine;

namespace StuntPig.Audio
{
    public sealed class HapticService : IHapticDriver
    {
        public bool IsSupported =>
#if UNITY_IOS || UNITY_ANDROID
            Application.isMobilePlatform;
#else
            false;
#endif

        public void Play(HapticIntensity intensity)
        {
            if (!IsSupported)
            {
                return;
            }

            var durationMs = intensity switch
            {
                HapticIntensity.Tiny => 8L,
                HapticIntensity.Small => 18L,
                HapticIntensity.Medium => 38L,
                HapticIntensity.Heavy => 65L,
                _ => 18L
            };

#if UNITY_ANDROID && !UNITY_EDITOR
            PlayAndroid(durationMs);
#elif UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
#else
            Handheld.Vibrate();
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static void PlayAndroid(long durationMs)
        {
            using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            if (vibrator == null)
            {
                Handheld.Vibrate();
                return;
            }

            vibrator.Call("vibrate", durationMs);
        }
#endif
    }
}