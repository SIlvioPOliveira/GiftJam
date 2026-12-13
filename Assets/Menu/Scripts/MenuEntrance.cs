using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuEntrance : MonoBehaviour
{
    [SerializeField] private RectTransform background;
    [SerializeField] private Image title;
    [SerializeField] private Image presents;
    [SerializeField] private Image claus;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Shader whiteShader;
    [SerializeField, Min(0.1f)] private float slideDuration = 1.25f;
    [SerializeField, Min(0.1f)] private float buttonDuration = 0.75f;
    [SerializeField, Min(0f)] private float buttonDelay = 0.24f;

    private Image blackScreen;
    private Material whiteMaterial;

    private void Awake()
    {
        var overlay = new GameObject("Abertura - preto", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        overlay.transform.SetParent(transform, false);
        if (background != null && background.parent == transform)
            overlay.transform.SetSiblingIndex(background.GetSiblingIndex() + 1);
        else
            overlay.transform.SetAsFirstSibling();
        var rect = overlay.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        blackScreen = overlay.GetComponent<Image>();
        blackScreen.color = Color.black;
        blackScreen.raycastTarget = false;
        if (whiteShader != null) whiteMaterial = new Material(whiteShader);
    }

    private IEnumerator Start()
    {
        if (background == null || title == null || presents == null || claus == null || exitButton == null || playButton == null || whiteMaterial == null)
        {
            Debug.LogError("MenuEntrance: confira as referências do menu e o shader de entrada.", this);
            Destroy(blackScreen.gameObject);
            yield break;
        }

        Canvas.ForceUpdateCanvases();
        var canvasRect = (RectTransform)transform;
        float screenWidth = canvasRect.rect.width;
        float screenHeight = canvasRect.rect.height;
        var images = new[] { title, presents, claus };
        var originals = new Material[images.Length];
        var rects = new[] { background, title.rectTransform, presents.rectTransform, claus.rectTransform };
        var destinations = new Vector2[rects.Length];
        for (int i = 0; i < rects.Length; i++) destinations[i] = rects[i].anchoredPosition;
        for (int i = 0; i < images.Length; i++)
        {
            originals[i] = images[i].material;
            images[i].material = whiteMaterial;
        }

        var exitState = PrepareButton(exitButton);
        var playState = PrepareButton(playButton);
        var starts = new[]
        {
            destinations[0] + Vector2.up * (screenHeight + background.rect.height) * 0.6f,
            destinations[1] + Vector2.up * (screenHeight + title.rectTransform.rect.height) * 0.6f,
            destinations[2] + Vector2.down * (screenHeight + presents.rectTransform.rect.height) * 0.6f,
            destinations[3] + Vector2.left * (screenWidth + claus.rectTransform.rect.width) * 0.6f
        };
        for (int i = 0; i < rects.Length; i++) rects[i].anchoredPosition = starts[i];

        float elapsed = 0f;
        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / slideDuration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            for (int i = 0; i < rects.Length; i++) rects[i].anchoredPosition = Vector2.LerpUnclamped(starts[i], destinations[i], ease);
            yield return null;
        }
        for (int i = 0; i < rects.Length; i++) rects[i].anchoredPosition = destinations[i];
        float revealTime = 0f;
        const float revealDuration = 0.3f;
        while (revealTime < revealDuration)
        {
            revealTime += Time.unscaledDeltaTime;
            blackScreen.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(revealTime / revealDuration));
            yield return null;
        }
        Destroy(blackScreen.gameObject);
        for (int i = 0; i < images.Length; i++) images[i].material = originals[i];
        yield return new WaitForSecondsRealtime(0.10f);
        for (int i = 0; i < images.Length; i++) images[i].material = whiteMaterial;
        yield return new WaitForSecondsRealtime(0.14f);
        for (int i = 0; i < images.Length; i++) images[i].material = originals[i];

        exitState.group.alpha = 1f;
        yield return SlideButton(exitState, screenHeight);
        yield return new WaitForSecondsRealtime(buttonDelay);
        playState.group.alpha = 1f;
        yield return SlideButton(playState, screenHeight);
    }

    private struct ButtonState
    {
        public Button button;
        public RectTransform rect;
        public CanvasGroup group;
        public MenuButtonMotion motion;
        public Vector2 destination;
        public bool interactable;
        public bool motionEnabled;
    }

    private static ButtonState PrepareButton(Button button)
    {
        var group = button.GetComponent<CanvasGroup>();
        if (group == null) group = button.gameObject.AddComponent<CanvasGroup>();
        var motion = button.GetComponent<MenuButtonMotion>();
        var state = new ButtonState { button = button, rect = button.GetComponent<RectTransform>(), group = group,
            motion = motion, destination = button.GetComponent<RectTransform>().anchoredPosition,
            interactable = button.interactable, motionEnabled = motion != null && motion.enabled };
        group.alpha = 0f;
        button.interactable = false;
        if (motion != null) motion.enabled = false;
        return state;
    }

    private IEnumerator SlideButton(ButtonState state, float screenHeight)
    {
        Vector2 start = state.destination + Vector2.down * (screenHeight + state.rect.rect.height) * 0.6f;
        state.rect.anchoredPosition = start;
        float elapsed = 0f;
        while (elapsed < buttonDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / buttonDuration) - 1f;
            float ease = 1f + 2.70158f * t * t * t + 1.70158f * t * t;
            state.rect.anchoredPosition = Vector2.LerpUnclamped(start, state.destination, ease);
            yield return null;
        }
        state.rect.anchoredPosition = state.destination;
        state.button.interactable = state.interactable;
        if (state.motion != null) state.motion.enabled = state.motionEnabled;
    }

    private void OnDestroy()
    {
        if (whiteMaterial != null) Destroy(whiteMaterial);
    }
}
