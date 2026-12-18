using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private bool superArmor;
    private Character character;
    private int maxHp;
    public int hp;

    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Material flashMaterial;
    private Coroutine flashRoutine;
    private float flashDuration = 0.08f;
    private ISoundControl _soundControl;
    [SerializeField] private Shader flashShader;
    [SerializeField] private SimpleSFXEvent _hitSound;
    [SerializeField] private SimpleSFXEvent _deathSound;

    public float Percent => (float)hp/maxHp;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.sharedMaterial;
        if (flashShader != null) flashMaterial = new Material(flashShader);

        character = GetComponent<Character>();
        maxHp = hp;
    }
    public void Initialize(ISoundControl soundControl)
    {
        _soundControl = soundControl;
    }
    public void TakeHit(int damage, float hitStun)
    {
        if (hp <= 0) return;
        hp -= damage;

        if (hp > 0)
        {
            _soundControl.PlaySFX(_hitSound);
            if (!superArmor) character.Stun(hitStun);
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());
            return;
        }

        // if hp <= 0, character dies
        _soundControl.PlaySFX(_deathSound);
        character.Kill();
        GetComponent<CharacterController>().enabled = false;
        Destroy(gameObject, 2.5f);
    }

    private IEnumerator Flash()
    {
        if (flashMaterial != null) spriteRenderer.sharedMaterial = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.sharedMaterial = originalMaterial;
        flashRoutine = null;
    }
}
