using UnityEngine;

public class ObjectHealth : MonoBehaviour
{
    public int hp;
    private BreakableSprite bs;

    [SerializeField] private SFXEventChannel _SFXChannel;
    [SerializeField] private SimpleSFXEvent _breakSound;
    private void Start() 
    {
        bs = GetComponent<BreakableSprite>();
        bs.hitsToBreak = hp;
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

        // if hp <= 0, disable collider and object explodes
        // KA-BOOM
        _SFXChannel.RaiseEvent(_breakSound);
        GetComponent<Collider>().enabled = false;
        StartCoroutine(bs.Explode());
    }
}
