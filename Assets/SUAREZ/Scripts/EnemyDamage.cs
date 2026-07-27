using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int health = 2; // cantidad golpes para que el enemy muera

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemigo derrotado");
        Destroy(gameObject);
    }
}
