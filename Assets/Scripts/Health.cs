using UnityEngine;

public class Health : MonoBehaviour
{
    private Character character;
    public int hp;
    private void Start()
    {
        character = GetComponent<Character>();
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
