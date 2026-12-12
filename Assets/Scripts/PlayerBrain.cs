using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBrain : MonoBehaviour
{

    private Movement movement;
    private Attacks attacks;
    private InputAction move, soft, hard;

    private void Awake()
    {
        movement = GetComponent<Movement>();
        attacks = GetComponent<Attacks>();
        move = InputSystem.actions.FindAction("Move");
        soft = InputSystem.actions.FindAction("SoftAttack");
        hard = InputSystem.actions.FindAction("HardAttack");
    }
    private void Update()
    {
        movement.Move(move.ReadValue<Vector2>());
        if (soft.triggered) attacks.RequestAttack(AttackType.Soft);
        if (hard.triggered) attacks.RequestAttack(AttackType.Hard);
        {
            
        }
    }
}
