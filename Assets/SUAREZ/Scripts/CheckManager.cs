using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;
    private Vector3 lastCheckpoint;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // opcional
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateCheckpoint(Vector3 newCheckpoint)
    {
        lastCheckpoint = newCheckpoint;
        Debug.Log("Checkpoint actualizado en: " + newCheckpoint);
    }

    public Vector3 GetLastCheckpoint()
    {
        return lastCheckpoint;
    }

    public bool HasCheckpoint()
    {
        return lastCheckpoint != Vector3.zero;
    }
}
