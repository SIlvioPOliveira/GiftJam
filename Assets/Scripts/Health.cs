using UnityEngine;

public class Health : MonoBehaviour
{
    public int hp;
    private bool SetupRan = false;
    public void Setup(int health)
    {
        hp = health;
        SetupRan = true;
    }

    private void Update()
    {
        if (!SetupRan) return;
    }

    public void ChangeHealth(int amount)
    {
        hp += amount;

        if (hp <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        Destroy(gameObject, 2.5f);
    }
}
