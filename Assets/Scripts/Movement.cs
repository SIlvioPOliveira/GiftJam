using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    private CharacterController controller;
    private InputAction moveAction;
    private float moveX;
    private float moveY;
    public float XSpeed = 3f;
    public float YSpeed = 1.5f;
    public bool CanMove = true;
    private void Start()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
    }
    private void Update()
    {
        moveX = moveAction.ReadValue<Vector2>().x;
        moveY = moveAction.ReadValue<Vector2>().y;

        if (CanMove)
        {

            //move horizontal and vertical using different speeds
            controller.Move(XSpeed * Time.deltaTime * new Vector3(moveX, 0f, 0f));
            controller.Move(YSpeed * Time.deltaTime * new Vector3(0f, moveY, 0f));
        }
    }
}
