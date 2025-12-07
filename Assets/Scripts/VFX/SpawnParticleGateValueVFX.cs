using UnityEngine;

public class SpawnParticleGateValueVFX : MonoBehaviour, IGateValueReaction
{
    [Header("Particle Prefabs")]
    [SerializeField] private GameObject smallParticlePrefab; // spawned each time value changes
    [SerializeField] private GameObject bigParticlePrefab;   // spawned when value reaches zero

    [Header("Particle FX Settings")]
    [SerializeField] private float particleLifetime = 2f; // how long before cleanup

    public void OnGateValueChanged(int value)
    {
        if (value > 0)
        {
            Debug.LogWarning("Spawn SMALL particle FX at gate value " + value);
            SpawnParticles(transform.position, smallParticlePrefab);
        }
        else
        {
            Debug.LogWarning("Spawn BIG particle FX at gate value " + value);
            SpawnParticles(transform.position, bigParticlePrefab);
        }
    }

    private void SpawnParticles(Vector3 position, GameObject prefab)
    {
        if (prefab == null) return;

        // Instantiate particle prefab at position
        GameObject fx = Instantiate(prefab, position, Quaternion.identity);

        // If it has a ParticleSystem, play it
        ParticleSystem ps = fx.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
            Destroy(fx, ps.main.duration + ps.main.startLifetime.constantMax);
        }
        else
        {
            // fallback: destroy after fixed lifetime
            Destroy(fx, particleLifetime);
        }
    }
}
