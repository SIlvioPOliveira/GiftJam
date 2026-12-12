using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AttackType { None, Soft, Hard }
[System.Serializable]
public class AttackData
{
    public string animationTrigger;
    public int damage = 1;
    public float startup = 0.1f;
    public float active = 0.1f;
    public float recovery = 0.2f;
    public float hitStun = 0.35f;
    public float reach = 1f;
    public float depthTolerance = 0.3f;
}
[System.Serializable]
public class SpecialCombo
{
    public string comboName;
    public AttackType[] attackSequence;
    public AttackData attack;
}
public class Attacks : MonoBehaviour
{
    private Character character;
    private Animator anim;
    private InputAction softAttackAction, hardAttackAction;
    private AttackType buffered = AttackType.None;
    private float bufferTimer, comboTimer;
    private Coroutine attackCoroutine;
    private readonly List<AttackType> attackHistory = new();

    [Header("Input")]
    [SerializeField] private float inputBufferDuration = 0.3f;
    [SerializeField] private float ComboResetTime = 0.6f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private AttackData softAttack;
    [SerializeField] private AttackData hardAttack;
    [SerializeField] private List<SpecialCombo> specialCombos;

    private void Start()
    {
        anim = GetComponent<Animator>();
        character = GetComponent<Character>();
        softAttackAction = InputSystem.actions.FindAction("SoftAttack");
        hardAttackAction = InputSystem.actions.FindAction("HardAttack");
    }
    private void OnEnable() => character.Interrupted += Cancel;
    private void OnDisable() => character.Interrupted -= Cancel;
    private void Update()
    {
        if (softAttackAction.triggered) Buffer(AttackType.Soft);
        if (hardAttackAction.triggered) Buffer(AttackType.Hard);

        // tick down timer to make a valid combo
        if (attackCoroutine == null && comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f) attackHistory.Clear();
        }

        // return if no attack is buffered
        if (buffered == AttackType.None) return;

        // execute buffered attack and then set it back to none once player can attack again
        if (character.CanAttack())
        {
            Execute(buffered);
            buffered = AttackType.None;
        }
        else if ((bufferTimer -= Time.deltaTime) <= 0f) buffered = AttackType.None;
    }

    private void Buffer(AttackType type)
    {
        buffered = type;
        bufferTimer = inputBufferDuration;
    }
    private void Execute(AttackType type)
    {
        // checks for combos and executes the appropriate attack data
        attackHistory.Add(type);
        AttackData data = FindCombo() ?? (type == AttackType.Soft ? softAttack : hardAttack);
        character.StartAttack();
        attackCoroutine = StartCoroutine(Perform(data));
    }

    private AttackData FindCombo()
    {
        foreach (SpecialCombo combo in specialCombos)
        {
            int start = attackHistory.Count - combo.attackSequence.Length;
            if (start < 0) continue;

            bool match = true;
            for (int i = 0; i < combo.attackSequence.Length && match; i++)
                match = attackHistory[start + i] == combo.attackSequence[i];

            if (!match) continue;
            attackHistory.Clear();
            return combo.attack;
        }
        return null;
    }

    private IEnumerator Perfomer(AttackData data)
    {
        // play animation
        if (anim && !string.IsNullOrEmpty(data.animationTrigger))
            anim.SetTrigger(data.animationTrigger);

        yield return new WaitForSeconds(data.startup);

        var alreadyHit = new HashSet<Health>();
        for (float t = 0f; t < data.active; t += Time.deltaTime)
        {
            CheckHits(data, alreadyHit);
            yield return null;
        }

        yield return new WaitForSeconds(data.recovery);

        attackCoroutine = null;
        comboTimer = ComboResetTime;
        character.EndAttack();
    }
    private void CheckHits(AttackData data, HashSet<Health> alreadyHit)
    {
        Vector3 center = transform.position + Vector3.right * (character.Facing * data.reach * 0.5f);
        Vector3 halfSize = new Vector3(data.reach * 0.5f, 1f, 0.5f);

        foreach (Collider col in Physics.OverlapBox(center, halfSize, Quaternion.identity, targetLayers))
        {
            if (!col.TryGetComponent(out Health target) || target.gameObject == gameObject) continue;

            // same lane check
            if (Mathf.Abs(target.transform.position.y - transform.position.y) > data.depthTolerance) continue;

            if (alreadyHit.Add(target)) target.TakeHit(data.damage, data.hitStun);
        }
    }
    private void Cancel()
    {
        if (attackCoroutine != null) StopCoroutine(attackCoroutine);
        attackCoroutine = null;
        buffered = AttackType.None;
        attackHistory.Clear();
    }
}
