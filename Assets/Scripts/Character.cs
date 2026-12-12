using System;
using UnityEngine;
public enum CharacterState { Free, Attacking, HitStun, Dead }

public class Character : MonoBehaviour
{
    // character general manager
    public CharacterState State { get; private set; } = CharacterState.Free;
    public int Facing { get; private set; } = 1;
    public event Action Interrupted;

    private SpriteRenderer sprite;
    private float stunTimer;

    private void Awake() => GetComponent<SpriteRenderer>();

    private void Update()
    {
        // hitstun
        if (State != CharacterState.HitStun) return;
        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0) State = CharacterState.Free;
    }
    public bool CanMove() => State == CharacterState.Free;
    public bool CanAttack() => State == CharacterState.Free;
    public void Face(float x)
    {
        if (x == 0f) return;
        Facing = x > 0f ? 1 : -1;
        sprite.flipX = Facing < 0; //default facing right, flip if facing left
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
    }
    public void Kill()
    {
        Interrupted?.Invoke();
        State = CharacterState.Dead;
    }
}
