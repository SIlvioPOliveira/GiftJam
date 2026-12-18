using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum BossMove { Slam, Charge, Throw, Summon }
[System.Serializable]
public class BossPhase
{
    [Range(0f, 1f)] public float startsAtHp = 1f;
    public BossMove[] moves;
    public float cooldown = 2f;
    public int maxMinions = 2;
}

public class BossAI : MonoBehaviour, ISoundControl
{
    [SerializeField] private BossPhase[] phases;
    [SerializeField] private EnemyAI minionPrefab;
    [SerializeField] private float meleeRange = 1.2f;

    [Header("Charge")]
    [SerializeField] private float chargeWindup = 0.01f;
    [SerializeField] private float chargeDuration = 1f;
    [SerializeField] private float chargeSpeedMultiplier = 3f;
    [SerializeField] private int chargeDamage = 3;
    [SerializeField] private SFXEventChannel _SFXChannel;
    private Character character;
    private Movement movement;
    private Attacks attacks;
    private Health health;
    private readonly List<EnemyAI> minions = new();
    private int phaseIndex;

    private EnemyDirector Director => EnemyDirector.Instance;
    private Transform Target => Director.Player.transform;

    private void Awake()
    {
        character = GetComponent<Character>();
        movement = GetComponent<Movement>();
        attacks = GetComponent<Attacks>();
        health = GetComponent<Health>();
    }
    private void Start() => StartCoroutine(Fight());
    private void Update()
    {
        if (character.State != CharacterState.Dead) return;

        StopAllCoroutines();
        Director.HoldTurns = false;

        // kill all minions with boss
        foreach (EnemyAI minion in minions)
            if (minion) minion.GetComponent<Health>().TakeHit(9999, 0f);

        enabled = false;
    }
    private IEnumerator Fight()
    {
        while (Director.HasTarget)
        {
            BossPhase phase = phases[phaseIndex];

            // entering a new phase opens with a summon
            if (phaseIndex + 1 < phases.Length && health.Percent <= phases[phaseIndex + 1].startsAtHp)
            {
                phase = phases[++phaseIndex];
                yield return Summon(phase);
            }

            BossMove move = phase.moves[Random.Range(0, phase.moves.Length)];
            minions.RemoveAll(m => !m || m.IsDead);
            if (move == BossMove.Summon && minions.Count >= phase.maxMinions) move = BossMove.Slam;

            Director.HoldTurns = move != BossMove.Summon;
            switch (move)
            {
                case BossMove.Slam: yield return Melee(AttackType.Hard); break;
                case BossMove.Charge: yield return Charge(); break;
                case BossMove.Summon: yield return Summon(phase); break;
            }
            Director.HoldTurns = false;

            yield return new WaitForSeconds(phase.cooldown);
        }
    }
    private void FaceTarget() => character.Face(Target.position.x - transform.position.x);
    private IEnumerator Approach(float range, float timeout)
    {
        // walk to range units beside the player in the same lane
        for (float t = 0f; t < timeout && Director.HasTarget; t += Time.deltaTime)
        {
            float side = transform.position.x >= Target.position.x ? 1f : -1f;
            Vector2 delta = Target.position + Vector3.right * (side * range) - transform.position;
            if (Mathf.Abs(delta.x) < 0.25f && Mathf.Abs(delta.y) < 0.15f) yield break;

            movement.Move(Vector2.ClampMagnitude(delta * 4f, 1f));
            FaceTarget();
            yield return null;
        }
    }
    private IEnumerator Melee(AttackType type)
    {
        yield return Approach(meleeRange, 3f);
        if (!Director.HasTarget) yield break;

        FaceTarget();
        attacks.TryAttack(type);
        yield return new WaitUntil(character.CanAttack);
    }
    private IEnumerator Charge()
    {
        yield return Approach(4f, 2f);
        if (!Director.HasTarget) yield break;

        FaceTarget();
        int direction = character.Facing; // locks direction he's facing
        yield return new WaitForSeconds(chargeWindup);

        for (float t = 0f; t < chargeDuration && Director.HasTarget; t += Time.deltaTime)
        {
            movement.Move(new Vector2(direction * chargeSpeedMultiplier, 0f));

            Vector3 delta = Target.position - transform.position;
            if (Mathf.Abs(delta.x) < meleeRange && Mathf.Abs(delta.y) < 0.4f)
            {
                Target.GetComponent<Health>().TakeHit(chargeDamage, 0.6f);
                break;
            }
            yield return null;
        }
    }
    private IEnumerator Summon(BossPhase phase)
    {
        yield return new WaitForSeconds(0.8f);

        minions.RemoveAll(m => !m || m.IsDead);
        while (minions.Count < phase.maxMinions)
        {
            float side = minions.Count % 2 == 0 ? 1f : 1f;
            Vector3 position = transform.position + Vector3.right * (side * 2f);
            minions.Add(Instantiate(minionPrefab, position, Quaternion.identity));
        }
    }
    public void PlaySFX(SimpleSFXEvent SFX)
    {
        _SFXChannel.RaiseEvent(SFX);
    }
    public void StopSFX(SimpleSFXEvent SFX)
    {
        _SFXChannel.StopSound(SFX);
    }
}