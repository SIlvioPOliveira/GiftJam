using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class BreakableSprite : MonoBehaviour
{
    [SerializeField, Min(1)] private int hitsToBreak = 5;
    [SerializeField, Min(0.01f)] private float flashDuration = 0.12f;
    [SerializeField] private Shader flashShader;
    [SerializeField, Range(1, 12)] private int columns = 6;
    [SerializeField, Range(1, 12)] private int rows = 6;
    [SerializeField] private float fragmentForce = 2.5f;
    [SerializeField] private float fragmentGravity = 0.7f;
    [SerializeField, Min(0.1f)] private float fragmentLifetime = 2.5f;
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.7f;

    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Material flashMaterial;
    private Coroutine flashRoutine;
    private int hits;
    private bool breaking;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.sharedMaterial;
        if (flashShader != null) flashMaterial = new Material(flashShader);
    }

    [ContextMenu("Run Hit")]
    public void Hit()
    {
        if (breaking || !isActiveAndEnabled || spriteRenderer.sprite == null) return;
        hits++;
        breaking = hits >= hitsToBreak;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashAndMaybeBreak());
    }

    private IEnumerator FlashAndMaybeBreak()
    {
        if (flashMaterial != null) spriteRenderer.sharedMaterial = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.sharedMaterial = originalMaterial;
        flashRoutine = null;
        if (breaking) StartCoroutine(Explode());
    }

    private IEnumerator Explode()
    {
        Sprite source = spriteRenderer.sprite;
        Rect sourceRect = source.rect;
        var fragments = new List<SpriteRenderer>();
        spriteRenderer.enabled = false;

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                float left = sourceRect.width * x / columns;
                float right = sourceRect.width * (x + 1) / columns;
                float bottom = sourceRect.height * y / rows;
                float top = sourceRect.height * (y + 1) / rows;
                var rect = new Rect(sourceRect.x + left, sourceRect.y + bottom, right - left, top - bottom);
                var fragmentSprite = Sprite.Create(source.texture, rect, new Vector2(0.5f, 0.5f), source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                var piece = new GameObject("Fragmento Claus");
                piece.transform.SetParent(transform.parent, false);
                Vector2 offset = new Vector2((left + right) * 0.5f - source.pivot.x, (bottom + top) * 0.5f - source.pivot.y) / source.pixelsPerUnit;
                piece.transform.position = transform.TransformPoint(offset);
                piece.transform.rotation = transform.rotation;
                piece.transform.localScale = transform.localScale;
                var pieceRenderer = piece.AddComponent<SpriteRenderer>();
                pieceRenderer.sprite = fragmentSprite;
                pieceRenderer.sharedMaterial = originalMaterial;
                pieceRenderer.color = spriteRenderer.color;
                pieceRenderer.sortingLayerID = spriteRenderer.sortingLayerID;
                pieceRenderer.sortingOrder = spriteRenderer.sortingOrder;
                var body = piece.AddComponent<Rigidbody2D>();
                body.gravityScale = fragmentGravity;
                Vector2 direction = ((Vector2)piece.transform.position - (Vector2)transform.position).normalized;
                if (direction.sqrMagnitude < 0.01f) direction = Random.insideUnitCircle.normalized;
                direction = (direction + Random.insideUnitCircle * 0.4f).normalized;
                body.AddForce(direction * Random.Range(fragmentForce * 0.6f, fragmentForce), ForceMode2D.Impulse);
                body.AddTorque(Random.Range(-1.5f, 1.5f), ForceMode2D.Impulse);
                fragments.Add(pieceRenderer);
            }
        }

        float elapsed = 0f;
        float fadeStart = Mathf.Max(0f, fragmentLifetime - fadeDuration);
        while (elapsed < fragmentLifetime)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01((elapsed - fadeStart) / Mathf.Max(0.01f, fragmentLifetime - fadeStart));
            foreach (var fragment in fragments)
            {
                if (fragment == null) continue;
                var color = fragment.color;
                color.a = spriteRenderer.color.a * alpha;
                fragment.color = color;
            }
            yield return null;
        }
        foreach (var fragment in fragments)
        {
            if (fragment == null) continue;
            Destroy(fragment.sprite);
            Destroy(fragment.gameObject);
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (flashMaterial != null) Destroy(flashMaterial);
    }
}
