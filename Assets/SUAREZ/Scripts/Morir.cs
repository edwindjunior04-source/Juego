using UnityEngine;

public class Morir : MonoBehaviour
{
    private Vector3 startPosition;
    private AudioSource audioSource;

    [Header("Sonido de muerte")]
    public AudioClip deathClip; 

    private void Start()
    {
        startPosition = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pincho")) // toca pincho
        {
            
            if (deathClip != null)
                audioSource.PlayOneShot(deathClip);

            
            Invoke(nameof(Respawn), 0.1f);
        }
    }

    private void Respawn()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.HasCheckpoint())
        {
            transform.position = CheckpointManager.Instance.GetLastCheckpoint();
        }
        else
        {
            transform.position = startPosition;
        }
    }
}
