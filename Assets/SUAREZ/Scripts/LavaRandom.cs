using UnityEngine;

public class LavaBurst : MonoBehaviour
{
    public ParticleSystem lavaParticles;

    [Header("Burst")]
    public float intervalMin = 0.35f;
    public float intervalMax = 0.80f;

    private float timer;
    private float nextBurst;

    void Start()
    {
        SetNextBurst();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextBurst)
        {
            EmitBurst();
            timer = 0f;
            SetNextBurst();
        }
    }

    void EmitBurst()
    {
        int count = Random.Range(6, 14);

        var emitParams = new ParticleSystem.EmitParams();
        for (int i = 0; i < count; i++)
        {
            emitParams.velocity = new Vector3(
                Random.Range(-0.5f, 0.5f),
                Random.Range(2.5f, 5.5f),
                0
            );

            emitParams.startSize = Random.Range(0.10f, 0.22f);
            lavaParticles.Emit(emitParams, 1);
        }
    }

    void SetNextBurst()
    {
        nextBurst = Random.Range(intervalMin, intervalMax);
    }
}
