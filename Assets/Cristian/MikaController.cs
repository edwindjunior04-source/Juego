using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MikaController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 7f;

    [Header("Componentes")]
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    [Header("Chequeo de suelo")]
    public Transform sueloCheck;
    public float radioCheck = 0.2f;
    public LayerMask capaSuelo;
    private bool enSuelo;

    private float movimiento;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Movimiento horizontal
        movimiento = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(movimiento * velocidad, rb.velocity.y);

        // Voltear sprite
        if (movimiento > 0) sprite.flipX = false;
        else if (movimiento < 0) sprite.flipX = true;

        // Chequear si está tocando el suelo
        enSuelo = Physics2D.OverlapCircle(sueloCheck.position, radioCheck, capaSuelo);

        // Saltar
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.velocity = new Vector2(rb.velocity.x, fuerzaSalto);
            animator.SetTrigger("Saltar");
        }

        // Actualizar parámetros del Animator
        animator.SetFloat("Velocidad", Mathf.Abs(movimiento));
        animator.SetBool("EnSuelo", enSuelo);
    }

    // Mostrar en la vista de escena el área de detección del suelo
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sueloCheck.position, radioCheck);
    }
}