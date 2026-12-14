using System.Runtime.CompilerServices;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private bool superArmor;
    private Character character;
    private int maxHp;
    public int hp;
    public float Percent => (float)hp/maxHp;
    private void Awake()
    {
        character = GetComponent<Character>();
        maxHp = hp;
    }
    public void TakeHit(int damage, float hitStun)
    {
        if (hp <= 0) return;
        hp -= damage;

        if (hp > 0)
        {
            if (!superArmor) character.Stun(hitStun);
            return;
        }

        // if hp <= 0, character dies
        character.Kill();
        GetComponent<CharacterController>().enabled = false;
        Destroy(gameObject, 2.5f);
    }
}
