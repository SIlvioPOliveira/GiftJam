using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.Table;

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
    [SerializeField] private Shader flashShader;

    public float Percent => (float)hp/maxHp;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalMaterial = spriteRenderer.sharedMaterial;
        if (flashShader != null) flashMaterial = new Material(flashShader);

        character = GetComponent<Character>();
        maxHp = hp;
    }
    public void TakeHit(int damage, float hitStun)
    {
        if (hp <= 0) return;
        hp -= damage;

        if (hp > 0)
        {
            if (!superArmor) character.Stun(hitStun);
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());
            return;
        }

        // if hp <= 0, character dies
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
