using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BreakableSprite))]
public class ClausBreakTestInput : MonoBehaviour
{
    private BreakableSprite breakable;

    private void Awake() => breakable = GetComponent<BreakableSprite>();

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            breakable.Hit();
    }
}
