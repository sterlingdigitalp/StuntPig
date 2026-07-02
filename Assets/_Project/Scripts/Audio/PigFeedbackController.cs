using StuntPig.Contracts.Animation;
using StuntPig.Contracts.Audio;
using StuntPig.Core.StateMachine;
using UnityEngine;

namespace StuntPig.Audio
{
    /// <summary>
    /// Event-driven audio and haptics controller for the StuntPig prototype.
    /// </summary>
    public sealed class PigFeedbackController : MonoBehaviour, IGameFeedbackController
    {
        [SerializeField] private bool preferAnimationSyncedCues = true;
        [SerializeField] private bool enableStuntLoopTicks = true;

        private AudioBusRouter busRouter;
        private MusicDirector musicDirector;
        private PigSoundLibrary sounds;
        private HapticService haptics;
        private AudioCueLog cueLog;
        private float stuntLoopTickTimer;
        private bool stuntLoopActive;

        public AudioBusRouter BusRouter => busRouter;
        public MusicDirector MusicDirector => musicDirector;
        public AudioCueLog CueLog => cueLog;
        public IHapticDriver Haptics => haptics;
        public bool PreferAnimationSyncedCues
        {
            get => preferAnimationSyncedCues;
            set => preferAnimationSyncedCues = value;
        }

        private void Awake()
        {
            var audioRoot = new GameObject("AudioBuses").transform;
            audioRoot.SetParent(transform, false);
            busRouter = new AudioBusRouter(audioRoot);
            musicDirector = new MusicDirector(busRouter);
            sounds = new PigSoundLibrary();
            haptics = new HapticService();
            cueLog = new AudioCueLog();
            musicDirector.SetState(MusicLayerState.Ambient, 0.2f);
        }

        private void Update()
        {
            if (!stuntLoopActive || !enableStuntLoopTicks)
            {
                return;
            }

            stuntLoopTickTimer += Time.deltaTime;
            if (stuntLoopTickTimer < 0.35f)
            {
                return;
            }

            stuntLoopTickTimer = 0f;
            PlayCue("stunt_loop_tick", sounds.StuntLoopTick, AudioBusType.Sfx, 0.35f, HapticIntensity.Tiny);
        }

        public void OnInputDetected()
        {
            if (ShouldSkipGestureFallback())
            {
                return;
            }

            PlayCue("gesture_input", sounds.InputTick, AudioBusType.Sfx, 1f, HapticIntensity.Small);
            PlayVocal(PigVocalType.Worried, 0.7f);
        }

        public void OnSuccess()
        {
            PlayCue("result_success", sounds.SuccessSting, AudioBusType.Sfx, 1f, HapticIntensity.Medium);
            PlayVocal(PigVocalType.Victory, 1f);
        }

        public void OnFail()
        {
            PlayCue("result_fail", sounds.FailSting, AudioBusType.Sfx, 1f, HapticIntensity.Heavy);
            PlayVocal(PigVocalType.Crash, 1f);
        }

        public void OnLuckySave()
        {
            PlayCue("result_lucky", sounds.LuckySting, AudioBusType.Sfx, 1f, HapticIntensity.Small);
            PlayVocal(PigVocalType.Surprised, 1f);
        }

        public void OnTimerComplete()
        {
            PlayCue("timer_complete", sounds.ReadyChime, AudioBusType.Ui, 1f, HapticIntensity.Small);
            PlayVocal(PigVocalType.Happy, 0.8f);
        }

        public void HandleGameStateChanged(GameStateType newState)
        {
            switch (newState)
            {
                case GameStateType.Idle:
                    stuntLoopActive = false;
                    musicDirector.SetState(MusicLayerState.Menu, 0.1f);
                    break;
                case GameStateType.Ready:
                    stuntLoopActive = false;
                    musicDirector.SetState(MusicLayerState.Ambient, 0.25f);
                    break;
                case GameStateType.StuntActive:
                    stuntLoopActive = true;
                    stuntLoopTickTimer = 0f;
                    musicDirector.SetState(MusicLayerState.Intensity, 0.75f);
                    if (!preferAnimationSyncedCues)
                    {
                        PlayCue("stunt_start", sounds.StuntLaunch, AudioBusType.Sfx, 1f, HapticIntensity.Small);
                        PlayVocal(PigVocalType.Happy, 0.8f);
                    }
                    break;
                case GameStateType.Recovering:
                    stuntLoopActive = false;
                    musicDirector.SetState(MusicLayerState.Ambient, 0.12f);
                    break;
                case GameStateType.Result:
                    stuntLoopActive = false;
                    musicDirector.SetState(MusicLayerState.Ambient, 0.3f);
                    break;
            }
        }

        public void HandleGestureCompleted(float accuracy)
        {
            if (ShouldSkipGestureFallback())
            {
                return;
            }

            PlayCue("gesture_complete", sounds.Impact, AudioBusType.Sfx, accuracy, HapticIntensity.Medium);
            PlayVocal(PigVocalType.Happy, accuracy);
        }

        public void HandleGestureFailed()
        {
            if (ShouldSkipGestureFallback())
            {
                return;
            }

            PlayCue("gesture_fail", sounds.Crash, AudioBusType.Sfx, 1f, HapticIntensity.Heavy);
            PlayVocal(PigVocalType.Scared, 1f);
        }

        public void HandleRecoveryStarted()
        {
            PlayCue("recovery_start", sounds.RecoveryExhale, AudioBusType.Pig, 0.7f, HapticIntensity.Tiny);
            PlayVocal(PigVocalType.Exhausted, 0.9f);
        }

        public void HandleTimerReduced()
        {
            PlayCue("timer_reduce", sounds.TimerReduce, AudioBusType.Ui, 1f, HapticIntensity.Tiny);
        }

        public void HandleAnimationPhase(PigAnimationPhase phase, PigAnimationPhase previous)
        {
            musicDirector.OnPhaseChanged(phase);

            switch (phase)
            {
                case PigAnimationPhase.Ready when previous == PigAnimationPhase.Recovery:
                    PlayCue("phase_ready_recover", sounds.ReadyChime, AudioBusType.Ui, 0.8f, HapticIntensity.Tiny);
                    PlayVocal(PigVocalType.Happy, 0.7f);
                    break;
                case PigAnimationPhase.Recovery:
                    PlayVocal(PigVocalType.Exhausted, 0.8f);
                    break;
            }
        }

        public void HandleAnimationCue(PigAnimationCueType cue, float intensity)
        {
            switch (cue)
            {
                case PigAnimationCueType.ReadyPop:
                    PlayCue("anim_ready_pop", sounds.ReadyPop, AudioBusType.Pig, intensity, HapticIntensity.Tiny);
                    PlayVocal(PigVocalType.Happy, intensity);
                    break;
                case PigAnimationCueType.StuntLaunch:
                    PlayCue("anim_stunt_launch", sounds.StuntLaunch, AudioBusType.Sfx, intensity, HapticIntensity.Small);
                    PlayVocal(PigVocalType.Happy, intensity);
                    break;
                case PigAnimationCueType.GestureKick:
                    PlayCue("anim_gesture_kick", sounds.InputTick, AudioBusType.Sfx, intensity, HapticIntensity.Small);
                    PlayVocal(PigVocalType.Worried, intensity);
                    break;
                case PigAnimationCueType.Impact:
                    PlayCue("anim_impact", sounds.Impact, AudioBusType.Pig, intensity, HapticIntensity.Medium);
                    break;
                case PigAnimationCueType.Crash:
                    PlayCue("anim_crash", sounds.Crash, AudioBusType.Pig, intensity, HapticIntensity.Heavy);
                    PlayVocal(PigVocalType.Crash, intensity);
                    break;
                case PigAnimationCueType.Bounce:
                    PlayCue("anim_bounce", sounds.Bounce, AudioBusType.Pig, intensity, HapticIntensity.Small);
                    break;
                case PigAnimationCueType.SuccessPose:
                    PlayCue("anim_success_pose", sounds.SuccessSting, AudioBusType.Pig, intensity * 0.65f);
                    PlayVocal(PigVocalType.Victory, intensity);
                    break;
                case PigAnimationCueType.LuckySaveMoment:
                    PlayCue("anim_lucky", sounds.LuckySting, AudioBusType.Pig, intensity, HapticIntensity.Small);
                    PlayVocal(PigVocalType.Surprised, intensity);
                    break;
                case PigAnimationCueType.RecoverySlump:
                    PlayCue("anim_recovery_slump", sounds.RecoveryExhale, AudioBusType.Pig, intensity, HapticIntensity.Tiny);
                    PlayVocal(PigVocalType.Exhausted, intensity);
                    break;
                case PigAnimationCueType.RecoveryExhale:
                    PlayCue("anim_recovery_exhale", sounds.RecoveryExhale, AudioBusType.Pig, intensity, HapticIntensity.Tiny);
                    PlayVocal(PigVocalType.Happy, intensity * 0.6f);
                    break;
            }
        }

        public void ReplayLastCue()
        {
            if (string.IsNullOrEmpty(cueLog.LastCue))
            {
                return;
            }

            PlayCue("replay_" + cueLog.LastCue, sounds.InputTick, AudioBusType.Sfx, 1f, HapticIntensity.Tiny);
        }

        public void TestHaptic(HapticIntensity intensity)
        {
            haptics.Play(intensity);
            cueLog.Add($"haptic_{intensity}");
        }

        private bool ShouldSkipGestureFallback()
        {
            return preferAnimationSyncedCues;
        }

        private void PlayCue(string cueId, AudioClip clip, AudioBusType bus, float volumeScale, HapticIntensity? haptic = null)
        {
            cueLog.Add(cueId);
            busRouter.PlayOneShot(bus, clip, volumeScale);
            if (haptic.HasValue)
            {
                haptics.Play(haptic.Value);
            }
        }

        private void PlayVocal(PigVocalType vocal, float intensity)
        {
            var clip = sounds.PlayVocal(vocal);
            busRouter.PlayOneShot(AudioBusType.Pig, clip, Mathf.Clamp01(intensity));
        }
    }
}