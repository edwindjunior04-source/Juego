using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private AudioSource audioSource;
    private ParticleSystem particles;
    private bool activated = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        particles = GetComponent<ParticleSystem>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!activated && collision.CompareTag("Player"))
        {
            activated = true; 

            
            CheckpointManager.Instance.UpdateCheckpoint(transform.position);

            
            if (audioSource != null)
                audioSource.Play();

            if (particles != null)
                particles.Play();

            Debug.Log("Checkpoint activado con efectos en " + transform.position);
        }
    }
}
