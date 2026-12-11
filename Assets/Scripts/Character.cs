using UnityEngine;

public class Character : MonoBehaviour
{
    // character general manager
    public bool Move = true;
    public bool Attacking = true;

    public void SetMove(bool value) => Move = value;
    public bool CanMove() { return Move; }
    public void SetAttack(bool value)
    {
        Attacking = value;
        SetMove(!value);
    }
    public bool IsAttacking() { return Attacking; }
}
