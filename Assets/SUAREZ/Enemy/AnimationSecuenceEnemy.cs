using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimationSequence : MonoBehaviour
{
    public enum TriggerMode { CameraViewport, Distance, RendererVisible }

    [Header("References")]
    [Tooltip("Si lo dejas vacío, se intentará buscar el Player por tag 'Player' en Start.")]
    public Transform player;

    [Header("Trigger")]
    public TriggerMode triggerMode = TriggerMode.CameraViewport;
    public float triggerDistance = 8f;      // solo si usas Distance

    [Header("Animación")]
    public string[] sequence = new string[] { "IDLE ENEMY", "RUN ENEMY", "ATTACK ENEMY", "HURT ENEMY" };
    [Tooltip("Duración (s) de cada animación en la secuencia (por defecto 8s).")]
    public float durationPerClip = 8f;

    private Animator animator;
    private bool sequenceStarted = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (player == null)
        {
            var t = GameObject.FindGameObjectWithTag("Player");
            if (t) player = t.transform;
        }
    }

    void Update()
    {
        if (sequenceStarted) return;

        switch (triggerMode)
        {
            case TriggerMode.Distance:
                if (player != null && Vector2.Distance(transform.position, player.position) <= triggerDistance)
                {
                    StartSequence();
                }
                break;

            case TriggerMode.CameraViewport:
                if (IsInCameraViewport())
                {
                    StartSequence();
                }
                break;

                // RendererVisible usa OnBecameVisible en este componente (ver abajo)
        }
    }

    private bool IsInCameraViewport()
    {
        if (Camera.main == null) return false;
        Vector3 vp = Camera.main.WorldToViewportPoint(transform.position);
        return vp.z > 0 && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
    }

    private void StartSequence()
    {
        if (!sequenceStarted)
        {
            sequenceStarted = true;
            StartCoroutine(PlaySequence());
        }
    }

    private IEnumerator PlaySequence()
    {
        for (int i = 0; i < sequence.Length; i++)
        {
            string clipName = sequence[i];
            if (!string.IsNullOrEmpty(clipName))
            {
                animator.Play(clipName);
            }
            yield return new WaitForSeconds(durationPerClip);
        }

        // secuencia finalizada - aquí puedes destruir el enemy, desactivarlo o volver a Idle si quieres:
        // animator.Play("Idle"); // opcional
        // gameObject.SetActive(false); // opcional
        Debug.Log("Enemy: secuencia completa");
    }

    // Opcional: si prefieres usar OnBecameVisible (triggerMode = RendererVisible)
    void OnBecameVisible()
    {
        if (triggerMode == TriggerMode.RendererVisible && !sequenceStarted)
        {
            StartSequence();
        }
    }
}
