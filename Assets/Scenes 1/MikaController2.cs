using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MikaController2 : MonoBehaviour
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
    private bool puedeMover = false;  // Flag para saber si ya puede moverse

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        // Iniciar la corrutina para esperar antes de mover al jugador
        StartCoroutine(EsperarYMover());
    }

    void Update()
    {
        // Si el jugador ya puede moverse, entonces aplicar el movimiento
        if (puedeMover)
        {
            // Movimiento horizontal
            rb.velocity = new Vector2(movimiento * velocidad, rb.velocity.y);

            // Voltear sprite dependiendo de la dirección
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
    }

    // Corrutina para esperar 5 segundos antes de mover al jugador
    private System.Collections.IEnumerator EsperarYMover()
    {
        yield return new WaitForSeconds(10f);  // Esperar 5 segundos
        movimiento = 1;  // Establecer el movimiento a la derecha
        puedeMover = true;  // Permitir que el jugador se mueva
    }

    // Mostrar en la vista de escena el área de detección del suelo
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(sueloCheck.position, radioCheck);
    }
}
