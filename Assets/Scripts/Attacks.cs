using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Attacks : MonoBehaviour
{
    private Character character;
    private Animator anim;

    [Header("Input")]
    private InputAction softAttackAction;
    private InputAction hardAttackAction;
    [SerializeField] private float inputBufferDuration = 0.3f;

    private AttackType bufferedAttack = AttackType.None;
    private float bufferTimer;

    private bool isAttacking;
    private bool canChainAttack;

    [Header("Special Combos")]
    [SerializeField] private List<SpecialCombo> specialCombos;
    private readonly List<AttackType> attackHistory = new();

    private void Start()
    {
        anim = GetComponent<Animator>();
        character = GetComponent<Character>();
        softAttackAction = InputSystem.actions.FindAction("SoftAttack");
        hardAttackAction = InputSystem.actions.FindAction("HardAttack");
    }
    private void Update()
    {
        // input registry + buffer for attacks
        RegisterInput();
        UpdateBuffer();


        // trigger attack if there's one buffered and the player is able to attack
        if (bufferedAttack != AttackType.None)
        {
            TryAttack();
        }
    }
    private void RegisterInput()
    {
        if (softAttackAction.triggered)
        {
            bufferedAttack = AttackType.Soft;
            bufferTimer = inputBufferDuration;
        }
        if (hardAttackAction.triggered)
        {
            bufferedAttack = AttackType.Hard;
            bufferTimer = inputBufferDuration;
        }
    }
    private void UpdateBuffer()
    {
        if (bufferedAttack == AttackType.None) return;

        bufferTimer -= Time.deltaTime;

        if (bufferTimer <= 0) bufferedAttack = AttackType.None;
    }
    private void TryAttack()
    {
        // check if player can attack (not already attacking and not in a combo window)
        if (isAttacking && !canChainAttack) return;

        AttackType attack = bufferedAttack;
        bufferedAttack = AttackType.None;

        ExecuteAttack(attack);
    }
    private void ExecuteAttack(AttackType attack)
    {
        // chain attacks
        //isAttacking = true; 
        //character.SetAttack(true);
        canChainAttack = false;

        Debug.Log($"Executing {attack} attack");
        // todo: play attack animation based on the attack type


        // check for combos
        attackHistory.Add(attack);
        CheckSpecialCombo();
    }
    private void CheckSpecialCombo()
    {
        foreach (SpecialCombo combo in specialCombos)
        {
            if (attackHistory.Count < combo.attackSequence.Length) continue;

            bool match = true;
            int startIndex = attackHistory.Count - combo.attackSequence.Length;

            for (int i = 0; i < combo.attackSequence.Length; i++)
            {
                if (attackHistory[startIndex + i] != combo.attackSequence[i])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                Debug.Log($"Special Combo Activated: {combo.comboName}");

                // todo: combo attack here
                //anim.SetTrigger(combo.animationTrigger);

                // clear attack history after a successful combo
                attackHistory.Clear();
                break;
            }
        }
    }
    public void OpenComboWindow() => canChainAttack = true;
    public void CloseComboWindow() => canChainAttack = false;
}

[System.Serializable]
public class SpecialCombo
{
    public string comboName;
    public AttackType[] attackSequence;
    public string animationTrigger;
}
public enum AttackType
{
    None,
    Soft,
    Hard
}