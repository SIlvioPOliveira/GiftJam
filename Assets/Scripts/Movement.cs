using UnityEngine;

public class Movement : MonoBehaviour
{
    public float XSpeed = 3f;
    public float YSpeed = 1.5f;

    private Character character;
    private CharacterController controller;
    private ISoundControl _soundControl;
    [SerializeField] private SimpleSFXEvent _walkSound;
    private bool _isWalking;
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        character = GetComponent<Character>();
        controller = GetComponent<CharacterController>();

        // disable collisions between Player and Enemy layers
        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        Physics.IgnoreLayerCollision(playerLayer, enemyLayer, true);
    }
    public void Move(Vector2 input)
    {
        if (!character.CanMove()) return;
        character.Face(input.x);
        controller.Move(Time.deltaTime * new Vector3(input.x * XSpeed, input.y * YSpeed, 0f));

        ManageWalkSFX(input);
    }

    private void ManageWalkSFX(Vector2 input)
    {
        if (input != Vector2.zero && !_isWalking)
        {
            _soundControl.PlaySFX(_walkSound);
            _isWalking = true;
        }
        else if (input == Vector2.zero)
        {
            _soundControl.StopSFX(_walkSound);
            _isWalking = false;
        }

        anim.SetBool("Walk", _isWalking);
    }
    public void Initialize(ISoundControl soundControl)
    {
        _soundControl = soundControl;
    }
}
