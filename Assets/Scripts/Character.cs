using System;
using UnityEngine;
public enum CharacterState { Free, Attacking, HitStun, Dead }

public class Character : MonoBehaviour
{
    public CharacterState State { get; private set; } = CharacterState.Free;
    public int Facing { get; private set; } = 1;
    public bool inverted = false;
    public event Action Interrupted;

    private SpriteRenderer sprite;
    private float stunTimer;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        // hitstun
        if (State != CharacterState.HitStun) return;
        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0)
        {
            anim.SetBool("Stun", false);
            State = CharacterState.Free;
        }
    }
    public bool CanMove() => State == CharacterState.Free;
    public bool CanAttack() => State == CharacterState.Free;
    public void Face(float x)
    {
        if (x == 0f) return;

        if (!inverted) // facing left
        {
            Facing = x > 0f ? 1 : -1;
            sprite.flipX = Facing > 0;
        }
        else // facing right
        {
            Facing = x > 0f ? 1 : -1;
            sprite.flipX = Facing < 0;
        }
    }
    public void StartAttack() => State = CharacterState.Attacking;
    public void EndAttack()
    {
        if (State == CharacterState.Attacking) State = CharacterState.Free;
    }
    public void Stun(float duration)
    {
        Interrupted?.Invoke();
        State = CharacterState.HitStun;
        stunTimer = duration;
        anim.SetBool("Stun", true);
    }
    public void Kill()
    {
        Interrupted?.Invoke();
        State = CharacterState.Dead;

        // call death animation
        // slight delay to Explode call so the sprite can update properly
        anim.SetBool("Dead", true);

        Invoke("Explode", .2f);
    }

    private void Explode()
    {
        BreakableSprite bs = GetComponent<BreakableSprite>();
        StartCoroutine(bs.Explode());
    }
}
