using UnityEngine;

public class GiftCollectible : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float pickupDistance = 0.65f;
    [SerializeField, Min(0f)] private float floatHeight = 0.08f;
    [SerializeField, Min(0f)] private float floatSpeed = 2f;
    private PlayerBrain player;
    private GiftCounter counter;
    private bool collected;
    private Vector3 restingPosition;
    private float floatPhase;

    private void Start()
    {
        restingPosition = transform.localPosition;
        floatPhase = Random.Range(0f, Mathf.PI * 2f);
        player = FindFirstObjectByType<PlayerBrain>();
        counter = FindFirstObjectByType<GiftCounter>();
    }

    private void Update()
    {
        if (collected) return;
        transform.localPosition = restingPosition + Vector3.up * (Mathf.Sin(Time.time * floatSpeed + floatPhase) * floatHeight);
        if (player == null) player = FindFirstObjectByType<PlayerBrain>();
        if (player == null) return;

        Vector2 distance = (Vector2)(player.transform.position - transform.position);
        if (distance.sqrMagnitude > pickupDistance * pickupDistance) return;

        collected = true;
        var sprite = GetComponent<SpriteRenderer>();
        if (counter != null) counter.Collect(sprite);
        gameObject.SetActive(false);
    }
}
