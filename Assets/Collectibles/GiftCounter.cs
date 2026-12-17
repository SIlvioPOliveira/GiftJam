using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GiftCounter : MonoBehaviour
{
    private int collected;
    private int total;
    private Canvas canvas;
    private Text counterText;
    private Image giftIcon;
    private Coroutine counterAnimation;
    private AudioSource audioSource;
    private AudioClip pickupSound;

    private void Start()
    {
        total = FindObjectsByType<GiftCollectible>(FindObjectsSortMode.None).Length;
        var canvasObject = new GameObject("Contador de presentes", typeof(RectTransform), typeof(Canvas));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.transform.SetParent(transform, false);

        var textObject = new GameObject("Quantidade", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(canvas.transform, false);
        counterText = textObject.GetComponent<Text>();
        counterText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        counterText.fontSize = 32;
        counterText.fontStyle = FontStyle.Bold;
        counterText.alignment = TextAnchor.UpperRight;
        counterText.color = Color.white;
        var rect = counterText.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-24f, -20f);
        rect.sizeDelta = new Vector2(180f, 50f);
        var outline = textObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2f, -2f);
        var iconObject = new GameObject("Ícone do presente", typeof(RectTransform), typeof(Image));
        iconObject.transform.SetParent(textObject.transform, false);
        giftIcon = iconObject.GetComponent<Image>();
        giftIcon.preserveAspect = true;
        giftIcon.raycastTarget = false;
        var iconRect = giftIcon.rectTransform;
        iconRect.anchorMin = iconRect.anchorMax = new Vector2(1f, 1f);
        iconRect.pivot = new Vector2(1f, 0.5f);
        iconRect.sizeDelta = new Vector2(36f, 36f);
        RefreshText();
        counterText.gameObject.SetActive(false);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0.25f;
        pickupSound = CreatePickupSound();
    }

    public void Collect(SpriteRenderer source)
    {
        collected++;
        if (source != null) giftIcon.sprite = source.sprite;
        RefreshText();
        if (counterAnimation != null) StopCoroutine(counterAnimation);
        counterAnimation = StartCoroutine(ShowCounter());
        audioSource.PlayOneShot(pickupSound);
        if (source != null && Camera.main != null)
            StartCoroutine(ShowParticles(Camera.main.WorldToScreenPoint(source.bounds.center)));
    }

    private void RefreshText()
    {
        if (counterText == null) return;
        counterText.text = collected + "/" + total;
        if (giftIcon != null)
            giftIcon.rectTransform.anchoredPosition = new Vector2(-counterText.preferredWidth - 8f, -18f);
    }

    private IEnumerator ShowCounter()
    {
        var rect = counterText.rectTransform;
        counterText.gameObject.SetActive(true);
        rect.anchoredPosition = new Vector2(-24f, -20f);
        yield return new WaitForSecondsRealtime(1.5f);
        float elapsed = 0f;
        const float duration = 0.5f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rect.anchoredPosition = Vector2.Lerp(new Vector2(-24f, -20f), new Vector2(rect.rect.width + 10f, -20f), t * t);
            yield return null;
        }
        counterText.gameObject.SetActive(false);
        counterAnimation = null;
    }

    private IEnumerator ShowParticles(Vector3 position)
    {
        const int count = 10;
        var pieces = new RectTransform[count];
        var images = new Image[count];
        var directions = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            var piece = new GameObject("Brilho de coleta", typeof(RectTransform), typeof(Image));
            piece.transform.SetParent(canvas.transform, false);
            images[i] = piece.GetComponent<Image>();
            images[i].raycastTarget = false;
            images[i].color = i % 2 == 0 ? new Color(1f, 0.85f, 0.25f) : Color.white;
            pieces[i] = piece.GetComponent<RectTransform>();
            pieces[i].anchorMin = pieces[i].anchorMax = Vector2.zero;
            pieces[i].sizeDelta = Vector2.one * Random.Range(4f, 8f);
            pieces[i].anchoredPosition = position;
            float angle = (i + Random.value * 0.5f) * Mathf.PI * 2f / count;
            directions[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(45f, 95f);
        }
        float elapsed = 0f;
        while (elapsed < 0.5f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / 0.5f);
            for (int i = 0; i < count; i++)
            {
                pieces[i].anchoredPosition = (Vector2)position + directions[i] * t;
                pieces[i].localScale = Vector3.one * (1f - t);
            }
            yield return null;
        }
        for (int i = 0; i < count; i++) Destroy(pieces[i].gameObject);
    }

    private static AudioClip CreatePickupSound()
    {
        const int sampleRate = 44100;
        var samples = new float[(int)(sampleRate * 0.18f)];
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-22f * t) * Mathf.Min(1f, t * 200f);
            samples[i] = envelope * (Mathf.Sin(2f * Mathf.PI * 880f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * 1320f * t)) * 0.5f;
        }
        var clip = AudioClip.Create("Som de coleta", samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
