using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    public Vector2 boxOffset = new (0.5f, 1f);
    public Vector2 boxSize = new (1f, 1f);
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
    private AttackType buffered = AttackType.None;
    private float bufferTimer, comboTimer;
    private Coroutine attackCoroutine;
    private readonly List<AttackType> attackHistory = new();
    private AttackData activeData;
    private Vector3 BoxCenter(AttackData data, int facing) => transform.position + new Vector3(data.boxOffset.x * facing, data.boxOffset.y, 0f);

    [Header("Input")]
    [SerializeField] private float inputBufferDuration = 0.3f;
    [SerializeField] private float ComboResetTime = 0.6f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private AttackData softAttack;
    [SerializeField] private AttackData hardAttack;
    [SerializeField] private List<SpecialCombo> specialCombos;

    [Header("Audio")]
    [SerializeField] private SimpleSFXEvent _softAttackSound;
    [SerializeField] private SimpleSFXEvent _hardAttackSound;
    [SerializeField] private SimpleSFXEvent _missAttackSound;
    private ISoundControl _soundControl;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        character = GetComponent<Character>();
    }
    public void Initialize(ISoundControl soundControl)
    {
        _soundControl = soundControl;
    }
    private void OnEnable() => character.Interrupted += Cancel;
    private void OnDisable() => character.Interrupted -= Cancel;
    private void Update()
    {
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

    public void RequestAttack(AttackType type) => Buffer(type);
    private void Buffer(AttackType type)
    {
        buffered = type;
        bufferTimer = inputBufferDuration;
    }

    public bool TryAttack(AttackType type)
    {
        if (!character.CanAttack()) return false;
        Execute(type);
        return true;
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

    private IEnumerator Perform(AttackData data)
    {
        AttackType attackType = buffered;
        // play animation
        if (anim && !string.IsNullOrEmpty(data.animationTrigger)) anim.SetTrigger(data.animationTrigger);

        yield return new WaitForSeconds(data.startup);

        var alreadyHit = new HashSet<GameObject>();
        for (float t = 0f; t < data.active; t += Time.deltaTime)
        {
            CheckHits(data, alreadyHit);
            yield return null;
        }

        PlayAttackAudio(attackType, alreadyHit.Count > 0);

        yield return new WaitForSeconds(data.recovery);

        attackCoroutine = null;
        comboTimer = ComboResetTime;
        character.EndAttack();
    }
    private void CheckHits(AttackData data, HashSet<GameObject> alreadyHit)
    {
        Vector3 halfSize = new(data.boxSize.x * 0.5f, data.boxSize.y * 0.5f, 0.5f);

        foreach (Collider col in Physics.OverlapBox(BoxCenter(data, character.Facing), halfSize, Quaternion.identity, targetLayers))
        {
            GameObject go = col.gameObject;
            if (go == gameObject) continue;
            if (Mathf.Abs(go.transform.position.y - transform.position.y) > data.depthTolerance) continue;
            if (col.TryGetComponent(out Health target)) { if (alreadyHit.Add(go)) target.TakeHit(data.damage, data.hitStun); }
            else if (col.TryGetComponent(out ObjectHealth obj)) { if (alreadyHit.Add(go)) obj.TakeHit(data.damage); }
        }
    }
    private void Cancel()
    {
        if (attackCoroutine != null) StopCoroutine(attackCoroutine);
        attackCoroutine = null;
        buffered = AttackType.None;
        attackHistory.Clear();
    }
    private void OnDrawGizmos()
    {
        if (activeData == null) return;
        Gizmos.color = Color.red;
        //Gizmos.DrawWireCube(BoxCenter(activeData, character.Facing), activeData.boxSize);
    }

    private void OnDrawGizmosSelected()
    {
        if (softAttack == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(BoxCenter(softAttack, 1), softAttack.boxSize);
    }

    private void PlayAttackAudio(AttackType type, bool hitSomething = true)
    {

        if (!hitSomething)
        {
            _soundControl.PlaySFX(_missAttackSound);
            return;
        }

        switch (type)
        {
            case AttackType.Hard:
                _soundControl.PlaySFX(_hardAttackSound);
                break;
            default:
                _soundControl.PlaySFX(_softAttackSound);
                break;
        }
    }
}
