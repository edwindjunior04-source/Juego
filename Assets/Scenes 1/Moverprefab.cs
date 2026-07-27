using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moverprefab : MonoBehaviour
{
    // Velocidad de movimiento
    public float velocidad = 5f;

    // Tiempo de espera antes de comenzar a moverse (en segundos)
    public float tiempoEspera = 15f;

    // Variable para controlar si el prefab ya empezó a moverse
    private bool empezarAMover = false;

    // Start es llamado antes de la primera actualización del frame
    void Start()
    {
        // Inicia la corrutina para esperar 15 segundos
        StartCoroutine(EsperarYMover());
    }

    // Corrutina para esperar y luego mover el prefab
    IEnumerator EsperarYMover()
    {
        // Espera el tiempo definido en segundos
        yield return new WaitForSeconds(tiempoEspera);

        // Después de esperar, comienza a mover el prefab
        empezarAMover = true;
    }

    // Update se llama una vez por frame
    void Update()
    {
        // Si la variable 'empezarAMover' es verdadera, comienza a mover el prefab
        if (empezarAMover)
        {
            // Mover el objeto a la derecha continuamente
            transform.Translate(Vector3.right * velocidad * Time.deltaTime);
        }
    }
}
