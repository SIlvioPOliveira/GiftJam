using UnityEngine;

public class ObjectHealth : MonoBehaviour
{
    public int hp;
    private BreakableSprite bs;
    private void Start() => bs.hitsToBreak = hp;

    private void Awake()
    {
        bs = GetComponent<BreakableSprite>();
    }
    public void TakeHit(int damage)
    {
        if (hp <= 0) return;
        hp -= damage;


        if (hp > 0)
        {
            StartCoroutine(bs.FlashAndMaybeBreak());
            return;
        }

        // if hp <= 0, object explodes
        StartCoroutine(bs.Explode());
        Destroy(gameObject, 2.5f);
    }
}
