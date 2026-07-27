using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int damage = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Colisión detectada con: " + collision.name);

        if (collision.CompareTag("Enemy"))
        {
            EnemyDamage enemy = collision.GetComponent<EnemyDamage>();
            if (enemy != null)
            {
                Debug.Log("Enemigo encontrado, aplicando daño.");
                enemy.TakeDamage(damage);
            }
            else
            {
                Debug.LogWarning("No se encontró EnemyDamage en " + collision.name);
            }
        }
    }
}
