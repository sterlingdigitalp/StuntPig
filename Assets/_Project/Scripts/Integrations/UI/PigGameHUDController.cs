using System.Collections.Generic;
using StuntPig.Contracts.UI;
using StuntPig.Core;
using StuntPig.Core.Events;
using StuntPig.Core.Sequencer;
using StuntPig.Core.StateMachine;
using StuntPig.Core.Stunt;
using StuntPig.Integrations.Animation;
using StuntPig.Integrations.Motion;
using StuntPig.Integrations.Performance;
using UnityEngine;
using UnityEngine.UI;

namespace StuntPig.Integrations.UI
{
    public sealed class PigGameHUDController : MonoBehaviour, IGameUIController
    {
        private const int MaxEventLogLines = 8;

        [SerializeField] private GameRoot gameRoot;
        [SerializeField] private bool developerMode;

        private readonly Queue<string> eventLog = new();

        private EventBus eventBus;
        private SystemsBuilder systemsBuilder;
        private DeviceMotionInputProvider deviceMotionInputProvider;
        private PigAnimationDebugController animationDebugController;
        private bool isSubscribed;

        private Text scoreText;
        private Text chaosText;
        private Text comboText;
        private Text stateText;
        private Text calibrationText;
        private Text gestureTitleText;
        private Text gestureDetailText;
        private Text timerText;
        private Text resultTitleText;
        private Text resultDetailText;
        private Text readyPopText;
        private Text developerLogText;
        private Text developerSummaryText;
        private Text developerToggleText;
        private Button primaryButton;
        private Button recalibrateButton;
        private Image gestureProgressFill;
        private Image recoveryFill;
        private Image resultBanner;
        private RectTransform hudRoot;
        private GameObject resultGroup;
        private GameObject developerPanel;

        private Text actPromptText;
        private Text wrongMotionText;
        private Text[] starIcons;
        private Button againButton;
        private Text againButtonLabel;
        private float againButtonTimer = -1f;
        private int currentActIndex = -1;
        private RectTransform topBar;
        private RectTransform bottomPanel;
        private Rect lastSafeArea;
        private int lastSafeScreenWidth = -1;
        private int lastSafeScreenHeight = -1;

        private GameStateType currentState = GameStateType.Idle;
        private int currentScore;
        private int currentChaos;
        private float currentCombo = 1f;
        private float recoveryDuration = 1f;
        private float recoveryRemaining;
        private float lastGestureProgress;
        private float lastGestureConfidence;
        private float lastGestureQuality;
        private int lastScoreDelta;
        private int lastChaosDelta;
        private string lastResultSummary = "Ready when you are.";

        private void Awake()
        {
            if (gameRoot == null)
            {
                gameRoot = GetComponentInParent<GameRoot>();
            }

            EnsureBuilt();
            CacheDeveloperTools();
            ApplyDeveloperMode();
        }

        private void Start()
        {
            TrySubscribe();
            RefreshAll();
            ApplySafeArea();
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Update()
        {
            ApplySafeArea();
            RefreshCalibration();
            RefreshDeveloperSummary();

            if (againButtonTimer > 0f)
            {
                againButtonTimer -= Time.unscaledDeltaTime;
                if (againButtonTimer <= 0f)
                {
                    againButtonTimer = -1f;
                    againButton.gameObject.SetActive(true);
                    primaryButton.gameObject.SetActive(false);
                }
            }
        }

        public void OnStateChanged(GameStateType previousState, GameStateType newState)
        {
            currentState = newState;
            AddLog($"State {newState}");
            UpdateStateDisplay();
            UpdatePrimaryButton();

            if (newState == GameStateType.Ready)
            {
                readyPopText.text = "Ready!";
                resultGroup.SetActive(false);
                SetGesture("Hold steady", 0f, "Start a stunt when the pig is ready.");
            }
            else if (newState == GameStateType.StuntActive)
            {
                readyPopText.text = "Go!";
                SetGesture("Gesture detected?", 0f, "Move the phone with one clean whip.");
            }
            else if (newState == GameStateType.Recovering)
            {
                readyPopText.text = "Recovering";
                SetGesture("Pig is catching breath", 0f, "Recovery timer is ticking down.");
            }
        }

        public void OnScoreChanged(int score, float comboMultiplier)
        {
            if (score != currentScore)
            {
                lastScoreDelta = score - currentScore;
            }

            currentScore = score;
            currentCombo = comboMultiplier;
            UpdateScoreDisplay();
        }

        public void OnTimerChanged(float remainingSeconds)
        {
            recoveryRemaining = Mathf.Max(0f, remainingSeconds);
            if (remainingSeconds > recoveryDuration)
            {
                recoveryDuration = remainingSeconds;
            }

            UpdateTimerDisplay();
        }

        public void OnResultShown(StuntOutcome outcome)
        {
            var title = outcome == StuntOutcome.Success
                ? "Stunt landed"
                : outcome == StuntOutcome.LuckySave
                    ? "Lucky save!"
                    : "Wipeout";

            resultTitleText.text = title;
            resultDetailText.text = lastResultSummary;
            resultBanner.color = outcome == StuntOutcome.Success
                ? new Color(0.11f, 0.52f, 0.26f, 0.92f)
                : outcome == StuntOutcome.LuckySave
                    ? new Color(0.82f, 0.55f, 0.08f, 0.94f)
                    : new Color(0.66f, 0.17f, 0.14f, 0.94f);
            resultGroup.SetActive(true);
            AddLog($"Result {outcome}");
        }

        private void TrySubscribe()
        {
            if (isSubscribed)
            {
                return;
            }

            if (gameRoot == null)
            {
                gameRoot = GetComponentInParent<GameRoot>();
            }

            eventBus = gameRoot != null ? gameRoot.EventBus : null;
            if (eventBus == null)
            {
                return;
            }

            eventBus.Subscribe<ScoreChangedEvent>(HandleScoreChanged);
            eventBus.Subscribe<ChaosChangedEvent>(HandleChaosChanged);
            eventBus.Subscribe<RecoveryTimerStartedEvent>(HandleRecoveryStarted);
            eventBus.Subscribe<RecoveryTimerReducedEvent>(HandleRecoveryReduced);
            eventBus.Subscribe<RecoveryTimerExpiredEvent>(HandleRecoveryExpired);
            eventBus.Subscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Subscribe<GestureUpdatedEvent>(HandleGestureUpdated);
            eventBus.Subscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Subscribe<GestureFailedEvent>(HandleGestureFailed);
            eventBus.Subscribe<StuntResolutionDetailsEvent>(HandleResolutionDetails);
            eventBus.Subscribe<PigAnimationCueEvent>(HandlePigCue);
            eventBus.Subscribe<ForceResetEvent>(HandleForceReset);
            eventBus.Subscribe<AgainButtonReadyEvent>(HandleAgainButtonReady);
            eventBus.Subscribe<AgainRequestedEvent>(HandleAgainRequested);
            eventBus.Subscribe<ActStartedEvent>(HandleActStarted);
            eventBus.Subscribe<ActFailedEvent>(HandleActFailedEvent);
            eventBus.Subscribe<ActCompletedEvent>(HandleActCompletedEvent);
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!isSubscribed || eventBus == null)
            {
                return;
            }

            eventBus.Unsubscribe<ScoreChangedEvent>(HandleScoreChanged);
            eventBus.Unsubscribe<ChaosChangedEvent>(HandleChaosChanged);
            eventBus.Unsubscribe<RecoveryTimerStartedEvent>(HandleRecoveryStarted);
            eventBus.Unsubscribe<RecoveryTimerReducedEvent>(HandleRecoveryReduced);
            eventBus.Unsubscribe<RecoveryTimerExpiredEvent>(HandleRecoveryExpired);
            eventBus.Unsubscribe<GestureStartedEvent>(HandleGestureStarted);
            eventBus.Unsubscribe<GestureUpdatedEvent>(HandleGestureUpdated);
            eventBus.Unsubscribe<GestureCompletedEvent>(HandleGestureCompleted);
            eventBus.Unsubscribe<GestureFailedEvent>(HandleGestureFailed);
            eventBus.Unsubscribe<StuntResolutionDetailsEvent>(HandleResolutionDetails);
            eventBus.Unsubscribe<PigAnimationCueEvent>(HandlePigCue);
            eventBus.Unsubscribe<ForceResetEvent>(HandleForceReset);
            eventBus.Unsubscribe<AgainButtonReadyEvent>(HandleAgainButtonReady);
            eventBus.Unsubscribe<AgainRequestedEvent>(HandleAgainRequested);
            eventBus.Unsubscribe<ActStartedEvent>(HandleActStarted);
            eventBus.Unsubscribe<ActFailedEvent>(HandleActFailedEvent);
            eventBus.Unsubscribe<ActCompletedEvent>(HandleActCompletedEvent);
            isSubscribed = false;
        }

        private void HandleScoreChanged(ScoreChangedEvent evt)
        {
            lastScoreDelta = evt.Delta;
            currentScore = evt.NewScore;
            currentCombo = evt.ComboMultiplier;
            UpdateScoreDisplay();
        }

        private void HandleChaosChanged(ChaosChangedEvent evt)
        {
            lastChaosDelta = evt.Delta;
            currentChaos = evt.NewChaos;
            chaosText.text = $"Chaos {currentChaos}";
        }

        private void HandleRecoveryStarted(RecoveryTimerStartedEvent evt)
        {
            recoveryDuration = Mathf.Max(0.01f, evt.DurationSeconds);
            recoveryRemaining = evt.DurationSeconds;
            UpdateTimerDisplay();
        }

        private void HandleRecoveryReduced(RecoveryTimerReducedEvent evt)
        {
            recoveryRemaining = evt.RemainingSeconds;
            AddLog($"Recovery -{evt.AmountReduced:0.0}s");
            UpdateTimerDisplay();
        }

        private void HandleRecoveryExpired(RecoveryTimerExpiredEvent evt)
        {
            recoveryRemaining = 0f;
            readyPopText.text = "Ready!";
            UpdateTimerDisplay();
        }

        private void HandleGestureStarted(GestureStartedEvent evt)
        {
            if (IsCurrentActPlaceholder())
            {
                return;
            }

            lastGestureProgress = 0.05f;
            lastGestureConfidence = evt.Confidence;
            lastGestureQuality = evt.Quality;
            SetGesture("Gesture detected", lastGestureProgress, FormatGesture(evt.Confidence, evt.Quality));
            AddLog($"Gesture {evt.GestureId} start");
        }

        private void HandleGestureUpdated(GestureUpdatedEvent evt)
        {
            if (IsCurrentActPlaceholder())
            {
                return;
            }

            lastGestureProgress = evt.Progress;
            lastGestureConfidence = evt.Confidence;
            lastGestureQuality = evt.Quality;
            SetGesture("Keep whipping", evt.Progress, FormatGesture(evt.Confidence, evt.Quality));
        }

        private void HandleGestureCompleted(GestureCompletedEvent evt)
        {
            if (IsCurrentActPlaceholder())
            {
                return;
            }

            lastGestureProgress = 1f;
            lastGestureConfidence = evt.Confidence;
            lastGestureQuality = evt.Quality;
            SetGesture("Gesture locked", 1f, $"Accuracy {evt.Accuracy:P0}  {FormatGesture(evt.Confidence, evt.Quality)}");
            AddLog($"Gesture {evt.GestureId} complete");
        }

        private void HandleGestureFailed(GestureFailedEvent evt)
        {
            if (IsCurrentActPlaceholder())
            {
                return;
            }

            SetGesture("Gesture missed", 0f, string.IsNullOrEmpty(evt.Reason) ? "Try a cleaner motion." : evt.Reason);
            AddLog($"Gesture {evt.GestureId} fail");
        }

        private void HandleResolutionDetails(StuntResolutionDetailsEvent evt)
        {
            currentCombo = evt.ComboMultiplierAfter;
            lastScoreDelta = evt.ScoreAwarded;
            lastChaosDelta = evt.ChaosAwarded;
            lastResultSummary = $"+{evt.ScoreAwarded} score  +{evt.ChaosAwarded} chaos  combo x{evt.ComboMultiplierAfter:0.0}";
            if (evt.LuckyTriggered)
            {
                lastResultSummary += "  saved";
            }

            if (evt.NearMiss)
            {
                lastResultSummary += "  near miss";
            }

            if (evt.MiracleRecoveryTriggered)
            {
                lastResultSummary += "  quick recovery";
            }

            UpdateScoreDisplay();
            AddLog($"Resolved {evt.Outcome}");
        }

        private void HandlePigCue(PigAnimationCueEvent evt)
        {
            AddLog($"Pig cue {evt.Cue}");
        }

        private void HandleForceReset(ForceResetEvent evt)
        {
            lastGestureProgress = 0f;
            lastScoreDelta = 0;
            lastChaosDelta = 0;
            resultGroup.SetActive(false);
            SetGesture("Reset", 0f, "Back to ready.");
        }

        private void HandleActStarted(ActStartedEvent evt)
        {
            currentActIndex = evt.ActIndex;
            againButtonTimer = -1f;
            againButton.gameObject.SetActive(false);
            primaryButton.gameObject.SetActive(false);
            wrongMotionText.text = "";

            if (!ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                OnActPrompt(evt.ActIndex, evt.ActId);
            }
        }

        private void HandleActFailedEvent(ActFailedEvent evt)
        {
            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            OnActFailed(evt.ActIndex, evt.Reason);
        }

        private void HandleActCompletedEvent(ActCompletedEvent evt)
        {
            if (ActPhaseGate.IsPlaceholderAct(evt.ActIndex))
            {
                return;
            }

            OnActScored(evt.ActIndex, evt.ScoreDelta);
        }

        private void HandleAgainButtonReady(AgainButtonReadyEvent evt)
        {
            againButtonTimer = evt.DelaySeconds;
        }

        private void HandleAgainRequested(AgainRequestedEvent evt)
        {
            againButtonTimer = -1f;
            againButton.gameObject.SetActive(false);
            primaryButton.gameObject.SetActive(false);
            actPromptText.text = "";
            wrongMotionText.text = "";
        }

        public void OnActPrompt(int actIndex, string actName)
        {
            var prompt = actIndex switch
            {
                0 => "Hold steady\u2026",
                1 => "PUMP L \u2194 PUMP R",
                2 => "Balance\u2026",
                3 => "Speed up!",
                4 => "Crouch\u2026 LOAD UP\u2026",
                5 => "POP!",
                6 => "Flip! Rotate\u2026",
                7 => "CATCH!",
                8 => "Spot landing\u2026",
                9 => "BEND!",
                10 => "LANDED!",
                _ => "Go!"
            };
            actPromptText.text = prompt;
        }

        public void OnActScored(int actIndex, int scoreDelta)
        {
            UpdateStyleMeter(actIndex);
        }

        public void OnActFailed(int actIndex, string reason)
        {
            actPromptText.text = reason ?? "Missed!";
            actPromptText.color = new Color(1f, 0.4f, 0.3f, 1f);
        }

        public void OnWrongMotion(int actIndex, string rejectedFamily)
        {
            var hint = actIndex switch
            {
                1 => "Tilt left \u2194 right!",
                5 => "Flick UP!",
                6 => "Roll wrist!",
                9 => "Dip DOWN!",
                _ => $"Use {rejectedFamily} here"
            };
            wrongMotionText.text = hint;
            wrongMotionText.color = new Color(1f, 0.5f, 0.3f, 1f);
        }

        private void UpdateStyleMeter(int actIndex)
        {
            if (starIcons == null) return;

            var starThresholds = new[] { 0f, 100f, 250f, 400f, 600f, 820f };
            var currentStyleScore = currentScore;

            for (var i = 0; i < 5; i++)
            {
                var filled = currentStyleScore >= starThresholds[i + 1];
                var starLabel = starIcons[i] as Text;
                if (starLabel != null)
                {
                    starLabel.text = "\u2605";
                    starLabel.color = filled
                        ? new Color(1f, 0.84f, 0.12f, 1f)
                        : new Color(0.3f, 0.3f, 0.3f, 0.4f);
                }
            }
        }

        private void HandleAgainAction()
        {
            if (eventBus == null)
            {
                TrySubscribe();
            }
            if (eventBus == null) return;

            eventBus.Publish(new AgainRequestedEvent(KickflipStuntDefinitionFactory.StuntId));
        }

        private void HandlePrimaryAction()
        {
            if (eventBus == null)
            {
                TrySubscribe();
            }

            if (eventBus == null)
            {
                return;
            }

            if (currentState == GameStateType.Ready || currentState == GameStateType.Idle)
            {
                eventBus.Publish(new StuntStartRequestedEvent(KickflipStuntDefinitionFactory.StuntId));
            }
        }

        private void ToggleDeveloperMode()
        {
            developerMode = !developerMode;
            ApplyDeveloperMode();
        }

        private void RequestCalibration()
        {
            CacheDeveloperTools();
            deviceMotionInputProvider?.RequestCalibration();
            AddLog("Recalibrate");
        }

        private void ApplyDeveloperMode()
        {
            CacheDeveloperTools();

            if (developerPanel != null)
            {
                developerPanel.SetActive(developerMode);
            }

            if (developerToggleText != null)
            {
                developerToggleText.text = developerMode ? "Dev: On" : "Dev";
            }

            if (systemsBuilder != null)
            {
                systemsBuilder.ShowDebugTuningPanel = developerMode;
            }

            if (deviceMotionInputProvider != null)
            {
                deviceMotionInputProvider.ShowDebugOverlay = developerMode;
            }

            if (animationDebugController != null)
            {
                animationDebugController.EnableAnimationDebugKeys = developerMode;
            }
        }

        private void CacheDeveloperTools()
        {
            if (gameRoot == null)
            {
                gameRoot = GetComponentInParent<GameRoot>();
            }

            if (gameRoot == null)
            {
                return;
            }

            systemsBuilder ??= gameRoot.GetComponent<SystemsBuilder>();
            deviceMotionInputProvider ??= gameRoot.MotionInputProvider as DeviceMotionInputProvider;
            animationDebugController ??= Object.FindAnyObjectByType<PigAnimationDebugController>();
        }

        private void RefreshAll()
        {
            UpdateStateDisplay();
            UpdateScoreDisplay();
            UpdateTimerDisplay();
            RefreshCalibration();
            RefreshDeveloperSummary();
            ApplyDeveloperMode();
        }

        private void UpdateStateDisplay()
        {
            stateText.text = currentState switch
            {
                GameStateType.Ready => "Ready",
                GameStateType.StuntActive => "Go!",
                GameStateType.Resolving => "Scoring",
                GameStateType.Result => "Result",
                GameStateType.Recovering => "Recover",
                _ => "Waking up"
            };
        }

        private void UpdateScoreDisplay()
        {
            scoreText.text = lastScoreDelta > 0
                ? $"Score {currentScore}  +{lastScoreDelta}"
                : $"Score {currentScore}";
            comboText.text = $"Combo x{Mathf.Max(1f, currentCombo):0.0}";
        }

        private void UpdateTimerDisplay()
        {
            var normalized = recoveryDuration <= 0f ? 0f : Mathf.Clamp01(recoveryRemaining / recoveryDuration);
            recoveryFill.fillAmount = normalized;
            timerText.text = recoveryRemaining > 0f ? $"{recoveryRemaining:0.0}s" : "Ready";
        }

        private void UpdatePrimaryButton()
        {
            var label = primaryButton.GetComponentInChildren<Text>();
            if (label == null)
            {
                return;
            }

            var canStart = currentState == GameStateType.Ready || currentState == GameStateType.Idle;
            primaryButton.interactable = canStart;
            label.text = canStart ? "Start stunt" : currentState == GameStateType.Recovering ? "Recovering" : "Stunting";
        }

        private void RefreshCalibration()
        {
            CacheDeveloperTools();
            if (deviceMotionInputProvider == null)
            {
                calibrationText.text = "Motion: Stub";
                recalibrateButton.interactable = false;
                return;
            }

            calibrationText.text = $"Motion: {deviceMotionInputProvider.CalibrationState}";
            recalibrateButton.interactable = true;
        }

        private void RefreshDeveloperSummary()
        {
            if (!developerMode || developerSummaryText == null)
            {
                return;
            }

            var motion = deviceMotionInputProvider != null
                ? $"{deviceMotionInputProvider.GestureState} / {deviceMotionInputProvider.LastEmittedMotionEvent}"
                : "Stub motion";
            developerSummaryText.text =
                $"State {currentState}\n" +
                $"Gesture progress {lastGestureProgress:P0}  confidence {lastGestureConfidence:P0}  quality {lastGestureQuality:P0}\n" +
                $"Score delta {lastScoreDelta}  chaos delta {lastChaosDelta}\n" +
                $"Motion {motion}";
        }

        private void SetGesture(string title, float progress, string detail)
        {
            gestureTitleText.text = title;
            gestureDetailText.text = detail;
            gestureProgressFill.fillAmount = Mathf.Clamp01(progress);
        }

        private void AddLog(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            eventLog.Enqueue(message);
            while (eventLog.Count > MaxEventLogLines)
            {
                eventLog.Dequeue();
            }

            if (developerLogText != null)
            {
                developerLogText.text = string.Join("\n", eventLog);
            }
        }

        private void EnsureBuilt()
        {
            if (transform is RectTransform host)
            {
                Stretch(host, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            }

            var existing = transform.Find("PigHUDRoot");
            if (existing != null)
            {
                Destroy(existing.gameObject);
            }

            var root = CreateRect("PigHUDRoot", transform);
            hudRoot = root;
            Stretch(root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var background = CreateImage("SoftBackdrop", root, new Color(0.02f, 0.025f, 0.03f, 0.08f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            topBar = CreatePanel("TopBar", root, new Color(0.03f, 0.04f, 0.05f, 0.78f));
            Stretch(topBar, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -110f), new Vector2(-24f, -24f));
            var topLayout = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            topLayout.padding = new RectOffset(20, 20, 14, 14);
            topLayout.spacing = 18;
            topLayout.childForceExpandWidth = true;
            topLayout.childForceExpandHeight = true;

            scoreText = CreateHudText("ScoreText", topBar, "Score 0", 30, TextAnchor.MiddleLeft, FontStyle.Bold);
            chaosText = CreateHudText("ChaosText", topBar, "Chaos 0", 24, TextAnchor.MiddleCenter, FontStyle.Bold);
            comboText = CreateHudText("ComboText", topBar, "Combo x1.0", 24, TextAnchor.MiddleRight, FontStyle.Bold);

            var stateBadge = CreatePanel("StateBadge", root, new Color(0.07f, 0.14f, 0.19f, 0.84f));
            Stretch(stateBadge, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-130f, -176f), new Vector2(130f, -126f));
            stateText = CreateHudText("StateText", stateBadge, "Waking up", 24, TextAnchor.MiddleCenter, FontStyle.Bold);

            var calibrationPanel = CreatePanel("CalibrationPanel", root, new Color(0.02f, 0.025f, 0.03f, 0.62f));
            Stretch(calibrationPanel, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -238f), new Vector2(-24f, -190f));
            var calibrationLayout = calibrationPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            calibrationLayout.padding = new RectOffset(18, 10, 8, 8);
            calibrationLayout.spacing = 12;
            calibrationLayout.childForceExpandWidth = true;
            calibrationText = CreateHudText("CalibrationText", calibrationPanel, "Motion: checking", 20, TextAnchor.MiddleLeft, FontStyle.Normal);
            recalibrateButton = CreateButton("RecalibrateButton", calibrationPanel, "Recalibrate", new Color(0.13f, 0.28f, 0.34f, 0.95f));
            recalibrateButton.onClick.AddListener(RequestCalibration);

            var gesturePanel = CreatePanel("GesturePanel", root, new Color(0.02f, 0.025f, 0.03f, 0.55f));
            Stretch(gesturePanel, new Vector2(0.08f, 0.38f), new Vector2(0.92f, 0.56f), Vector2.zero, Vector2.zero);
            var gestureLayout = gesturePanel.gameObject.AddComponent<VerticalLayoutGroup>();
            gestureLayout.padding = new RectOffset(20, 20, 12, 12);
            gestureLayout.spacing = 6;
            gestureTitleText = CreateHudText("GestureTitle", gesturePanel, "Hold steady", 28, TextAnchor.MiddleCenter, FontStyle.Bold);
            gestureDetailText = CreateHudText("GestureDetail", gesturePanel, "Start a stunt when the pig is ready.", 19, TextAnchor.MiddleCenter, FontStyle.Normal);
            var gestureTrack = CreatePanel("GestureTrack", gesturePanel, new Color(1f, 1f, 1f, 0.16f));
            gestureTrack.sizeDelta = new Vector2(0f, 16f);
            gestureTrack.gameObject.AddComponent<LayoutElement>().minHeight = 16f;
            gestureProgressFill = CreateImage("GestureFill", gestureTrack, new Color(0.95f, 0.78f, 0.22f, 0.95f));
            gestureProgressFill.type = Image.Type.Filled;
            gestureProgressFill.fillMethod = Image.FillMethod.Horizontal;
            gestureProgressFill.fillAmount = 0f;
            Stretch(gestureProgressFill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var stylePanel = CreatePanel("StyleMeter", root, new Color(0f, 0f, 0f, 0.35f));
            Stretch(stylePanel, new Vector2(0.28f, 1f), new Vector2(0.72f, 1f), new Vector2(0f, -136f), new Vector2(0f, -114f));
            var styleLayout = stylePanel.gameObject.AddComponent<HorizontalLayoutGroup>();
            styleLayout.padding = new RectOffset(4, 4, 4, 4);
            styleLayout.spacing = 6;
            styleLayout.childAlignment = TextAnchor.MiddleCenter;
            starIcons = new Text[5];
            var starColorFilled = new Color(1f, 0.84f, 0.12f, 1f);
            var starColorEmpty = new Color(0.3f, 0.3f, 0.3f, 0.4f);
            for (var i = 0; i < 5; i++)
            {
                var star = CreatePanel($"Star{i}", stylePanel, starColorEmpty);
                star.gameObject.AddComponent<LayoutElement>().preferredWidth = 28f;
                var starLabel = CreateHudText($"StarLabel{i}", star, i < 3 ? "\u2605" : "\u2606", 22, TextAnchor.MiddleCenter, FontStyle.Bold);
                starLabel.color = starColorEmpty;
                starIcons[i] = starLabel;
            }

            actPromptText = CreateHudText("ActPrompt", root, "", 22, TextAnchor.MiddleCenter, FontStyle.Bold);
            var promptRect = actPromptText.rectTransform;
            promptRect.SetParent(root, false);
            Stretch(promptRect, new Vector2(0.18f, 0.28f), new Vector2(0.82f, 0.36f), Vector2.zero, Vector2.zero);

            wrongMotionText = CreateHudText("WrongMotion", root, "", 17, TextAnchor.MiddleCenter, FontStyle.Normal);
            var wrongRect = wrongMotionText.rectTransform;
            wrongRect.SetParent(root, false);
            Stretch(wrongRect, new Vector2(0.18f, 0.22f), new Vector2(0.82f, 0.28f), Vector2.zero, Vector2.zero);
            wrongMotionText.color = new Color(1f, 0.5f, 0.3f, 0.9f);

            bottomPanel = CreatePanel("BottomPanel", root, new Color(0.03f, 0.04f, 0.05f, 0.82f));
            Stretch(bottomPanel, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(24f, 24f), new Vector2(-24f, 190f));
            var bottomLayout = bottomPanel.gameObject.AddComponent<VerticalLayoutGroup>();
            bottomLayout.padding = new RectOffset(18, 18, 16, 16);
            bottomLayout.spacing = 10;
            timerText = CreateHudText("TimerText", bottomPanel, "Ready", 24, TextAnchor.MiddleCenter, FontStyle.Bold);
            var recoveryTrack = CreatePanel("RecoveryTrack", bottomPanel, new Color(1f, 1f, 1f, 0.16f));
            recoveryTrack.gameObject.AddComponent<LayoutElement>().minHeight = 18f;
            recoveryFill = CreateImage("RecoveryFill", recoveryTrack, new Color(0.3f, 0.86f, 0.95f, 0.96f));
            recoveryFill.type = Image.Type.Filled;
            recoveryFill.fillMethod = Image.FillMethod.Horizontal;
            recoveryFill.fillAmount = 0f;
            Stretch(recoveryFill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            readyPopText = CreateHudText("ReadyPopText", bottomPanel, "Ready!", 22, TextAnchor.MiddleCenter, FontStyle.Bold);
            primaryButton = CreateButton("PrimaryButton", bottomPanel, "Start stunt", new Color(0.91f, 0.23f, 0.37f, 0.98f));
            primaryButton.gameObject.GetComponent<LayoutElement>().minHeight = 76f;
            primaryButton.onClick.AddListener(HandlePrimaryAction);

            againButton = CreateButton("AgainButton", bottomPanel, "AGAIN", new Color(0.95f, 0.65f, 0.08f, 0.98f));
            againButton.gameObject.GetComponent<LayoutElement>().minHeight = 68f;
            againButton.gameObject.SetActive(false);
            againButton.onClick.AddListener(HandleAgainAction);

            resultGroup = CreatePanel("ResultBanner", root, new Color(0.1f, 0.1f, 0.1f, 0.9f)).gameObject;
            resultBanner = resultGroup.GetComponent<Image>();
            Stretch(resultGroup.GetComponent<RectTransform>(), new Vector2(0.06f, 0.58f), new Vector2(0.94f, 0.72f), Vector2.zero, Vector2.zero);
            var resultLayout = resultGroup.AddComponent<VerticalLayoutGroup>();
            resultLayout.padding = new RectOffset(18, 18, 12, 12);
            resultLayout.spacing = 4;
            resultTitleText = CreateHudText("ResultTitle", resultGroup.transform, "Result", 31, TextAnchor.MiddleCenter, FontStyle.Bold);
            resultDetailText = CreateHudText("ResultDetail", resultGroup.transform, "Score and chaos", 19, TextAnchor.MiddleCenter, FontStyle.Normal);
            resultGroup.SetActive(false);

            var devButton = CreateButton("DeveloperToggle", root, "Dev", new Color(0.08f, 0.09f, 0.11f, 0.82f));
            Stretch(devButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-120f, -64f), new Vector2(-24f, -24f));
            developerToggleText = devButton.GetComponentInChildren<Text>();
            devButton.onClick.AddListener(ToggleDeveloperMode);

            developerPanel = CreatePanel("DeveloperPanel", root, new Color(0f, 0f, 0f, 0.86f)).gameObject;
            Stretch(developerPanel.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0.38f), new Vector2(24f, 210f), new Vector2(-24f, -24f));
            var devLayout = developerPanel.AddComponent<VerticalLayoutGroup>();
            devLayout.padding = new RectOffset(18, 18, 12, 12);
            devLayout.spacing = 8;
            developerSummaryText = CreateHudText("DeveloperSummary", developerPanel.transform, "Developer mode", 18, TextAnchor.UpperLeft, FontStyle.Normal);
            developerLogText = CreateHudText("DeveloperLog", developerPanel.transform, "Events", 16, TextAnchor.UpperLeft, FontStyle.Normal);
            developerPanel.SetActive(false);

            ApplySafeArea();
        }

        private void ApplySafeArea()
        {
            if (hudRoot == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            var safe = Screen.safeArea;
            if (safe == lastSafeArea &&
                Screen.width == lastSafeScreenWidth &&
                Screen.height == lastSafeScreenHeight)
            {
                return;
            }

            lastSafeArea = safe;
            lastSafeScreenWidth = Screen.width;
            lastSafeScreenHeight = Screen.height;

            var anchorMin = safe.position;
            var anchorMax = safe.position + safe.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            hudRoot.anchorMin = anchorMin;
            hudRoot.anchorMax = anchorMax;
            hudRoot.offsetMin = Vector2.zero;
            hudRoot.offsetMax = Vector2.zero;
        }

        private bool IsCurrentActPlaceholder()
        {
            return currentActIndex >= 0 && ActPhaseGate.IsPlaceholderAct(currentActIndex);
        }

        private static string FormatGesture(float confidence, float quality)
        {
            return $"Confidence {confidence:P0}  Quality {quality:P0}";
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            var rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return rect;
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            var rect = CreateRect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static Text CreateHudText(string name, Transform parent, string text, int fontSize, TextAnchor alignment, FontStyle style)
        {
            var rect = CreateRect(name, parent);
            var label = rect.gameObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.alignment = alignment;
            label.color = Color.white;
            label.text = text;
            label.raycastTarget = false;
            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            var layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = Mathf.Max(30f, fontSize + 10f);
            layout.flexibleWidth = 1f;
            return label;
        }

        private static Button CreateButton(string name, Transform parent, string label, Color color)
        {
            var rect = CreatePanel(name, parent, color);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            var text = CreateHudText("Label", rect, label, 20, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var layout = rect.gameObject.GetComponent<LayoutElement>() ?? rect.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 52f;
            return button;
        }

        private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }
    }
}
