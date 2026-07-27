using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    public Transform leftPoint;
    public Transform rightPoint;

    private Rigidbody2D rb;
    private bool movingRight = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (movingRight)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);

            if (transform.position.x >= rightPoint.position.x)
                Flip();
        }
        else
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);

            if (transform.position.x <= leftPoint.position.x)
                Flip();
        }
    }

    private void Flip()
    {
        movingRight = !movingRight;

        // Invertir el sprite para que mire al otro lado
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
