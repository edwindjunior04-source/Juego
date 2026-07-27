using UnityEngine;

public class SeguimientoCamara : MonoBehaviour
{
    public Transform target;   // El jugador
    public float smoothSpeed = 0.125f;
    public Vector3 offset;     // Ajusta la posición de la cámara

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
        }
    }
}
