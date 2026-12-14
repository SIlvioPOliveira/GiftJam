using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float XSpeed = 3f;
    public float YSpeed = 1.5f;

    private Character character;
    private CharacterController controller;

    private void Awake()
    {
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
    }
}
