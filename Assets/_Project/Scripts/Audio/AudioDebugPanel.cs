using System.Text;
using StuntPig.Contracts.Audio;
using UnityEngine;

namespace StuntPig.Audio
{
    /// <summary>
    /// Runtime audio debug overlay with mute, bus volumes, cue log, and haptic tests.
    /// Toggle with P in Play Mode.
    /// </summary>
    public sealed class AudioDebugPanel : MonoBehaviour
    {
        [SerializeField] private PigFeedbackController feedbackController;
        [SerializeField] private bool visibleOnStart;

        private bool isVisible;
        private Rect panelRect = new Rect(12f, 120f, 360f, 420f);
        private Vector2 scroll;

        private void Awake()
        {
            if (feedbackController == null)
            {
                feedbackController = GetComponentInChildren<PigFeedbackController>();
            }

            isVisible = visibleOnStart;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                isVisible = !isVisible;
            }
        }

        private void OnGUI()
        {
            if (!isVisible || feedbackController == null || feedbackController.BusRouter == null)
            {
                return;
            }

            GUI.depth = 0;
            panelRect = GUI.Window(9102, panelRect, DrawPanel, "Audio Debug (P)");
        }

        private void DrawPanel(int id)
        {
            var router = feedbackController.BusRouter;
            var cueLog = feedbackController.CueLog;
            var builder = new StringBuilder();

            GUILayout.Label($"Haptics supported: {feedbackController.Haptics.IsSupported}");
            router.SetMuted(GUILayout.Toggle(router.IsMuted, "Mute all"));

            DrawBusSlider("Master", AudioBusType.Master, router);
            DrawBusSlider("Music", AudioBusType.Music, router);
            DrawBusSlider("SFX", AudioBusType.Sfx, router);
            DrawBusSlider("Pig", AudioBusType.Pig, router);
            DrawBusSlider("UI", AudioBusType.Ui, router);

            GUILayout.Space(6f);
            if (GUILayout.Button("Replay last cue"))
            {
                feedbackController.ReplayLastCue();
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Tiny")) feedbackController.TestHaptic(HapticIntensity.Tiny);
            if (GUILayout.Button("Small")) feedbackController.TestHaptic(HapticIntensity.Small);
            if (GUILayout.Button("Med")) feedbackController.TestHaptic(HapticIntensity.Medium);
            if (GUILayout.Button("Heavy")) feedbackController.TestHaptic(HapticIntensity.Heavy);
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            builder.AppendLine($"Last: {cueLog.LastCue}");
            foreach (var entry in cueLog.Entries)
            {
                builder.AppendLine(entry);
            }

            scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(140f));
            GUILayout.Label(builder.ToString());
            GUILayout.EndScrollView();

            GUI.DragWindow();
        }

        private static void DrawBusSlider(string label, AudioBusType bus, AudioBusRouter router)
        {
            var volume = router.GetBusVolume(bus);
            GUILayout.Label($"{label}: {volume:0.00}");
            var next = GUILayout.HorizontalSlider(volume, 0f, 1f);
            if (!Mathf.Approximately(next, volume))
            {
                router.SetBusVolume(bus, next);
            }
        }
    }
}