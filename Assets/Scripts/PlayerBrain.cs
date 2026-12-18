using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBrain : MonoBehaviour, ISoundControl
{

    private Movement movement;
    private Attacks attacks;
    private Health _health;
    private InputAction move, soft, hard;

    [SerializeField] private SFXEventChannel _SFXChannel;

    private void Awake()
    {
        movement = GetComponent<Movement>();
        movement.Initialize(this);
        attacks = GetComponent<Attacks>();
        attacks.Initialize(this);
        _health = GetComponent<Health>();
        _health.Initialize(this);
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

    public void PlaySFX(SimpleSFXEvent SFX)
    {
        _SFXChannel.RaiseEvent(SFX);
    }
    public void StopSFX(SimpleSFXEvent SFX)
    {
        _SFXChannel.StopSound(SFX);
    }
}

public interface ISoundControl
{
    void PlaySFX(SimpleSFXEvent SFX);
    void StopSFX(SimpleSFXEvent SFX);
}
