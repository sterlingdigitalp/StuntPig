using StuntPig.Audio;
using StuntPig.Contracts.Animation;
using StuntPig.Contracts.Audio;
using StuntPig.Contracts.UI;
using StuntPig.Core;
using StuntPig.Core.Core;
using StuntPig.Integrations.Performance;
using StuntPig.Debug;
using StuntPig.Integrations.Animation;
using StuntPig.Integrations.Audio;
using StuntPig.Integrations.Motion;
using StuntPig.Integrations.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StuntPig.Integrations
{
    /// <summary>
    /// Builds the v0.1 prototype hierarchy at runtime so the scene stays playable without manual wiring.
    /// </summary>
    public sealed class PrototypeWiring : MonoBehaviour
    {
        private enum MotionProviderMode
        {
            Auto,
            Stub,
            Device
        }

        private enum AnimationControllerMode
        {
            Auto,
            Stub,
            Pig
        }

        private enum FeedbackControllerMode
        {
            Auto,
            Stub,
            Pig
        }

        private enum HudControllerMode
        {
            Legacy,
            Pig
        }

        [SerializeField] private bool buildOnAwake = true;
        [SerializeField] private MotionProviderMode motionProviderMode = MotionProviderMode.Auto;
        [SerializeField] private AnimationControllerMode animationControllerMode = AnimationControllerMode.Pig;
        [SerializeField] private FeedbackControllerMode feedbackControllerMode = FeedbackControllerMode.Pig;
        [SerializeField] private HudControllerMode hudControllerMode = HudControllerMode.Pig;

        private void Awake()
        {
            if (!buildOnAwake)
            {
                return;
            }

            BuildIfNeeded();
        }

        [ContextMenu("Build Prototype Hierarchy")]
        public void BuildIfNeeded()
        {
            var root = EnsureChild<Transform>("GameRoot");
            var bootstrap = EnsureComponent<GameBootstrap>(root.gameObject);
            var gameRoot = EnsureComponent<GameRoot>(root.gameObject);
            var systemsBuilder = EnsureComponent<SystemsBuilder>(root.gameObject);

            var stubMotionProvider = EnsureComponent<StubMotionInputProvider>(root.gameObject);
            var deviceMotionProvider = EnsureComponent<DeviceMotionInputProvider>(root.gameObject);
            var motionProvider = SelectMotionProvider(stubMotionProvider, deviceMotionProvider);
            var stubAnimationController = EnsureComponent<StubAnimationController>(root.gameObject);
            var pigVisual = EnsureChild<Transform>("PigVisual");
            pigVisual.SetParent(root, false);
            var pigAnimationController = EnsureComponent<PigAnimationController>(pigVisual.gameObject);
            var pigAnimationDebug = EnsureComponent<PigAnimationDebugController>(pigVisual.gameObject);
            AssignPrivateField(pigAnimationDebug, "pigAnimationController", pigAnimationController);
            var animationController = SelectAnimationController(stubAnimationController, pigAnimationController);
            var audioRoot = EnsureChild<Transform>("Audio");
            audioRoot.SetParent(root, false);
            var stubFeedbackController = EnsureComponent<StubFeedbackController>(root.gameObject);
            var pigFeedbackController = EnsureComponent<PigFeedbackController>(audioRoot.gameObject);
            var audioDebugPanel = EnsureComponent<AudioDebugPanel>(audioRoot.gameObject);
            var pigAudioBridge = EnsureComponent<PigAudioEventBridge>(root.gameObject);
            var feedbackBridge = EnsureComponent<FeedbackEventBridge>(root.gameObject);
            var feedbackController = SelectFeedbackController(
                stubFeedbackController,
                pigFeedbackController,
                pigAudioBridge,
                feedbackBridge);
            AssignPrivateField(audioDebugPanel, "feedbackController", pigFeedbackController);
            var motionBridge = EnsureComponent<ActMotionBridge>(root.gameObject);
            var animationBridge = EnsureComponent<AnimationEventBridge>(root.gameObject);

            var performanceRoot = EnsureChild<Transform>("Performance");
            performanceRoot.SetParent(root, false);
            var cameraDirector = EnsureComponent<CameraDirector>(performanceRoot.gameObject);
            AssignPrivateField(cameraDirector, "defaultTarget", pigVisual);

            var performanceConductor = EnsureComponent<PerformanceConductor>(performanceRoot.gameObject);

            var debug = EnsureChild<Transform>("Debug");
            debug.SetParent(root, false);
            var debugInput = EnsureComponent<DebugInputController>(debug.gameObject);

            var uiRoot = EnsureChild<RectTransform>("UI");
            uiRoot.SetParent(root, false);
            StretchRectTransformFullScreen(uiRoot);
            var canvas = EnsureComponent<Canvas>(uiRoot.gameObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            var canvasScaler = EnsureComponent<CanvasScaler>(uiRoot.gameObject);
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(1080f, 1920f);
            canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            canvasScaler.matchWidthOrHeight = 0.5f;
            EnsureComponent<GraphicRaycaster>(uiRoot.gameObject);

            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var eventSystemObject = new GameObject("EventSystem");
                eventSystemObject.AddComponent<EventSystem>();
                eventSystemObject.AddComponent<StandaloneInputModule>();
            }

            var hud = EnsureChild<RectTransform>("GameHUD");
            hud.SetParent(uiRoot, false);
            StretchRectTransformFullScreen(hud);
            var legacyHudController = EnsureComponent<GameHUDController>(hud.gameObject);
            var pigHudController = EnsureComponent<PigGameHUDController>(hud.gameObject);
            var uiBridge = EnsureComponent<UIEventBridge>(hud.gameObject);

            var stateText = CreateHudLabel(hud, "StateLabel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), "State: Idle");
            var scoreText = CreateHudLabel(hud, "ScoreLabel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -50f), "Score: 0");
            var timerText = CreateHudLabel(hud, "TimerLabel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -80f), "Timer: --");
            var resultText = CreateHudLabel(hud, "ResultLabel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, "Result: --");

            AssignPrivateField(legacyHudController, "stateText", stateText);
            AssignPrivateField(legacyHudController, "scoreText", scoreText);
            AssignPrivateField(legacyHudController, "timerText", timerText);
            AssignPrivateField(legacyHudController, "resultText", resultText);
            AssignPrivateField(pigHudController, "gameRoot", gameRoot);
            var hudController = SelectHudController(
                legacyHudController,
                pigHudController,
                stateText,
                scoreText,
                timerText,
                resultText);

            AssignPrivateField(gameRoot, "gameBootstrap", bootstrap);
            AssignPrivateField(gameRoot, "motionInputProviderBehaviour", motionProvider);
            AssignPrivateField(gameRoot, "animationControllerBehaviour", (MonoBehaviour)animationController);
            AssignPrivateField(gameRoot, "gameUiControllerBehaviour", (MonoBehaviour)hudController);
            AssignPrivateField(gameRoot, "feedbackControllerBehaviour", (MonoBehaviour)feedbackController);
            AssignPrivateField(pigAudioBridge, "pigFeedbackController", pigFeedbackController);
            AssignPrivateField(pigAudioBridge, "gameRoot", gameRoot);
            AssignPrivateField(gameRoot, "actMotionBridge", motionBridge);
            AssignPrivateField(gameRoot, "animationEventBridge", animationBridge);
            AssignPrivateField(gameRoot, "uiEventBridge", uiBridge);
            AssignPrivateField(gameRoot, "feedbackEventBridge", feedbackBridge);

            AssignPrivateField(motionBridge, "gameRoot", gameRoot);
            AssignPrivateField(animationBridge, "gameRoot", gameRoot);
            AssignPrivateField(uiBridge, "gameRoot", gameRoot);
            AssignPrivateField(feedbackBridge, "gameRoot", gameRoot);
            AssignPrivateField(debugInput, "gameBootstrap", bootstrap);
            AssignPrivateField(systemsBuilder, "gameBootstrap", bootstrap);

            var gameConfigField = typeof(GameBootstrap).GetField("_gameConfig",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (gameConfigField != null)
            {
                var config = ScriptableObject.CreateInstance<GameConfig>();
                var enableField = typeof(GameConfig).GetField("_enableStuntSequencer",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (enableField != null)
                {
                    enableField.SetValue(config, true);
                }
                gameConfigField.SetValue(bootstrap, config);
            }

            bootstrap.SetAutoInitializeOnStart(false);
            bootstrap.Initialize();
            pigAnimationController.BindEventBus(bootstrap.Context?.EventBus);

            cameraDirector.SetEventBus(bootstrap.Context?.EventBus);
            performanceConductor.Initialize(
                bootstrap.Context?.EventBus,
                pigAnimationController,
                pigHudController,
                cameraDirector);

            var usePigAnimation = animationControllerMode == AnimationControllerMode.Pig ||
                animationControllerMode == AnimationControllerMode.Auto;
            pigFeedbackController.PreferAnimationSyncedCues = usePigAnimation;

            ConfigureMainCamera(pigVisual);
            EnsureSceneLighting();
        }

        private static void ConfigureMainCamera(Transform pigVisual)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            var pigFocus = pigVisual != null
                ? pigVisual.position + new Vector3(0f, 0.6f, 0f)
                : new Vector3(0f, 0.6f, 0f);

            camera.transform.position = pigFocus + new Vector3(0f, 0.45f, -3.6f);
            camera.transform.LookAt(pigFocus);
            camera.fieldOfView = 42f;
            camera.nearClipPlane = 0.1f;
            camera.backgroundColor = new Color(0.55f, 0.78f, 0.92f, 1f);
        }

        private static void EnsureSceneLighting()
        {
            if (Object.FindAnyObjectByType<Light>() != null)
            {
                return;
            }

            var lightObject = new GameObject("PrototypeKeyLight");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f);
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
        }

        private static void StretchRectTransformFullScreen(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private IGameFeedbackController SelectFeedbackController(
            StubFeedbackController stubFeedbackController,
            PigFeedbackController pigFeedbackController,
            PigAudioEventBridge pigAudioBridge,
            FeedbackEventBridge feedbackBridge)
        {
            var usePig = feedbackControllerMode == FeedbackControllerMode.Pig ||
                feedbackControllerMode == FeedbackControllerMode.Auto;

            stubFeedbackController.enabled = !usePig;
            pigFeedbackController.enabled = usePig;
            pigAudioBridge.enabled = usePig;
            feedbackBridge.enabled = !usePig;

            if (pigFeedbackController.transform.parent != null)
            {
                pigFeedbackController.transform.parent.gameObject.SetActive(usePig);
            }

            return usePig ? pigFeedbackController : stubFeedbackController;
        }

        private IGameUIController SelectHudController(
            GameHUDController legacyHudController,
            PigGameHUDController pigHudController,
            params Text[] legacyLabels)
        {
            var usePig = hudControllerMode == HudControllerMode.Pig;

            legacyHudController.enabled = !usePig;
            pigHudController.enabled = usePig;

            foreach (var label in legacyLabels)
            {
                if (label != null)
                {
                    label.gameObject.SetActive(!usePig);
                }
            }

            if (usePig)
            {
                return pigHudController;
            }

            return legacyHudController;
        }

        private IStuntAnimationController SelectAnimationController(
            StubAnimationController stubAnimationController,
            PigAnimationController pigAnimationController)
        {
            var usePig = animationControllerMode == AnimationControllerMode.Pig ||
                animationControllerMode == AnimationControllerMode.Auto;

            stubAnimationController.enabled = !usePig;
            pigAnimationController.enabled = usePig;

            if (pigAnimationController.transform.parent != null)
            {
                pigAnimationController.transform.parent.gameObject.SetActive(usePig);
            }

            return usePig ? pigAnimationController : stubAnimationController;
        }

        private MonoBehaviour SelectMotionProvider(
            StubMotionInputProvider stubMotionProvider,
            DeviceMotionInputProvider deviceMotionProvider)
        {
            var useDevice = motionProviderMode == MotionProviderMode.Device ||
                (motionProviderMode == MotionProviderMode.Auto && Application.isMobilePlatform);

            stubMotionProvider.enabled = !useDevice;
            deviceMotionProvider.enabled = useDevice;

            return useDevice ? deviceMotionProvider : stubMotionProvider;
        }

        private static T EnsureChild<T>(string name) where T : Component
        {
            var existing = GameObject.Find(name);
            if (existing != null)
            {
                return GetOrAddComponent<T>(existing);
            }

            var created = new GameObject(name);
            return GetOrAddComponent<T>(created);
        }

        private static T GetOrAddComponent<T>(GameObject target) where T : Component
        {
            if (typeof(T) == typeof(Transform))
            {
                return target.transform as T;
            }

            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            var component = target.GetComponent<T>();
            return component != null ? component : target.AddComponent<T>();
        }

        private static Text CreateHudLabel(
            RectTransform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPosition,
            string defaultText)
        {
            var labelObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(parent, false);

            var rect = labelObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = anchorMin;
            rect.sizeDelta = new Vector2(500f, 30f);
            rect.anchoredPosition = anchoredPosition;

            var text = labelObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 22;
            text.color = Color.white;
            text.alignment = TextAnchor.UpperLeft;
            text.text = defaultText;
            return text;
        }

        private static void AssignPrivateField(Object target, string fieldName, Object value)
        {
            if (target == null)
            {
                return;
            }

            var field = target.GetType().GetField(
                fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
