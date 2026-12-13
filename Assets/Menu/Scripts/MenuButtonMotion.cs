using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float swayDegrees = 2f;
    [SerializeField] private float swaySpeed = 1.6f;
    [SerializeField] private float hoverScale = 1.1f;
    [SerializeField] private float popScale = 1.17f;
    [SerializeField] private float popDuration = 0.2f;
    [SerializeField] private float scaleSpeed = 12f;
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField, Range(0f, 1f)] private float hoverVolume = 1f;
    [SerializeField, Range(0f, 300f)] private float pitchVariationCents = 100f;

    private Vector3 initialScale;
    private Quaternion initialRotation;
    private Image buttonImage;
    private Color initialColor;
    private AudioSource hoverAudio;
    private AudioClip hoverClip;
    private float individualSwaySpeed;
    private bool hovered;
    private float popStarted = float.NegativeInfinity;

    private void Awake()
    {
        initialScale = transform.localScale;
        initialRotation = transform.localRotation;
        buttonImage = GetComponent<Image>();
        if (buttonImage != null) initialColor = buttonImage.color;
        int buttonIndex = 1;
        if (transform.parent != null)
        {
            for (int i = 0; i < transform.GetSiblingIndex(); i++)
                if (transform.parent.GetChild(i).GetComponent<MenuButtonMotion>() != null) buttonIndex++;
        }
        individualSwaySpeed = swaySpeed * (1f + 0.25f * buttonIndex);
        hoverClip = Resources.Load<AudioClip>("Audio/MenuHover");
        hoverAudio = gameObject.AddComponent<AudioSource>();
        hoverAudio.playOnAwake = false;
        hoverAudio.spatialBlend = 0f;
    }

    private void Update()
    {
        transform.localRotation = initialRotation * Quaternion.Euler(0f, 0f,
            Mathf.Sin(Time.unscaledTime * individualSwaySpeed) * swayDegrees);

        float elapsed = Time.unscaledTime - popStarted;
        float pop = hovered && popDuration > 0f && elapsed < popDuration
            ? Mathf.Sin(Mathf.Clamp01(elapsed / popDuration) * Mathf.PI) : 0f;
        float target = hovered ? hoverScale + (popScale - hoverScale) * pop : 1f;
        float blend = 1f - Mathf.Exp(-scaleSpeed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, initialScale * target, blend);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
        popStarted = Time.unscaledTime;
        if (buttonImage != null) buttonImage.color = initialColor * hoverColor;
        if (hoverClip != null)
        {
            float cents = Random.Range(-pitchVariationCents, pitchVariationCents);
            hoverAudio.pitch = Mathf.Pow(2f, cents / 1200f);
            hoverAudio.PlayOneShot(hoverClip, hoverVolume * 0.65f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        if (buttonImage != null) buttonImage.color = initialColor;
    }

    private void OnDisable()
    {
        hovered = false;
        if (buttonImage != null) buttonImage.color = initialColor;
        transform.localScale = initialScale;
        transform.localRotation = initialRotation;
    }

}
