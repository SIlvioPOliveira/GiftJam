using Unity.VisualScripting;
using UnityEngine;

public class EnemyAI : MonoBehaviour, ISoundControl
{
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private float reactionDelay = 0.25f;
    [SerializeField] private float maxTurnDuration = 3f;
    [SerializeField] private int minHits = 1;
    [SerializeField] private int maxHits = 2;
    [SerializeField] private SFXEventChannel _SFXChannel;

    private Character character;
    private Movement movement;
    private Attacks attacks;
    private Health _health;
    private int hitsLeft;
    private float turnTimer, alignedTime;

    public bool HasTurn { get; private set; }
    public float LastTurnEnd { get; private set; }
    public Vector3 WaitPoint { get; set; }
    public bool IsDead => character.State == CharacterState.Dead;
    public bool CanTakeTurn => !HasTurn && character.State == CharacterState.Free;
    private void Awake()
    {
        character = GetComponent<Character>();
        movement = GetComponent<Movement>();
        movement.Initialize(this);
        attacks = GetComponent<Attacks>();
        attacks.Initialize(this);
        _health = GetComponent<Health>();
        _health.Initialize(this);
        WaitPoint = transform.position;
    }
    private void Start() => EnemyDirector.Instance.Register(this);
    private void OnDestroy() { if (EnemyDirector.Instance) EnemyDirector.Instance.Unregister(this); }
    public void StartTurn()
    {
        HasTurn = true;
        hitsLeft = Random.Range(minHits, maxHits + 1);
        turnTimer = maxTurnDuration;
        alignedTime = 0f;
    }

    private void EndTurn()
    {
        HasTurn = false;
        LastTurnEnd = Time.time;
        EnemyDirector.Instance.TurnEnded();
    }

    private void Update()
    {
        // getting hit or dying forfeits the turn
        if (character.State is CharacterState.HitStun or CharacterState.Dead)
        {
            if (HasTurn) EndTurn();
            return;
        }

        // don't do anything if the player is dead
        if (!EnemyDirector.Instance.HasTarget) return;

        // engage player if has turn, else reposition to wait point
        if (HasTurn) Engage();
        else
        {
            MoveTowards(WaitPoint);
            FacePlayer();
        }
    }
    private void Engage()
    {
        if (!character.CanAttack()) return; // mid-attack

        turnTimer -= Time.deltaTime;
        if (hitsLeft <= 0 || turnTimer <= 0f)
        {
            EndTurn();
            return;
        }

        Vector3 player = EnemyDirector.Instance.Player.transform.position;
        float side = transform.position.x >= player.x ? 1f : -1f;
        Vector3 spot = player + Vector3.right * (side * attackRange);

        bool aligned = Mathf.Abs(spot.x - transform.position.x) < 0.2f &&
                       Mathf.Abs(spot.y - transform.position.y) < 0.15f;

        if (!aligned)
        {
            alignedTime = 0f;
            MoveTowards(spot);
            FacePlayer();
            return;
        }

        FacePlayer();
        alignedTime += Time.deltaTime;
        if (alignedTime >= reactionDelay && attacks.TryAttack(AttackType.Soft)) hitsLeft--;
    }
    private void MoveTowards(Vector3 target)
    {
        Vector2 delta = target - transform.position;
        movement.Move(Vector2.ClampMagnitude(delta * 4f, 1f));
    }

    private void FacePlayer()
    {
        character.Face(EnemyDirector.Instance.Player.transform.position.x - transform.position.x);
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
