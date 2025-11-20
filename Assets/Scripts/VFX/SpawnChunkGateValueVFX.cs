using UnityEngine;

public class SpawnChunkGateValueVFX : MonoBehaviour, IGateValueReaction
{
    [Header("Chunk prefabs")]
    [SerializeField] private GameObject smallChunkPrefab;   // spawned each time value changes
    [SerializeField] private GameObject bigChunkPrefab;     // spawned when value reaches zero

    [Header("Chunk FX Settings")]
    [SerializeField] private float burstForce = 10f;
    [SerializeField] private float torqueForce = 20f;
    [SerializeField] private float extraGravity = 30f;
    [SerializeField] private float chunkLifetime = 2f;

    public void OnGateValueChanged(int value)
    {
        if (value > 0)
        {
            Debug.LogWarning("Spawn SMALL chunks at gate value " + value);
            SpawnChunks(transform.position, smallChunkPrefab);
        }
        else
        {
            Debug.LogWarning("Spawn BIG chunks at gate value " + value);
            SpawnChunks(transform.position, bigChunkPrefab);
        }
    }

    private void SpawnChunks(Vector3 position, GameObject prefab)
    {
        if (prefab == null) return;

        GameObject chunkParent = Instantiate(prefab, position, Quaternion.identity);

        foreach (Transform child in chunkParent.transform)
        {
            Rigidbody rb = child.GetComponent<Rigidbody>();
            if (rb == null)
                rb = child.gameObject.AddComponent<Rigidbody>();

            rb.mass = 0.2f;
            rb.linearDamping = 0;
            rb.angularDamping = 0;

            rb.AddForce(Random.onUnitSphere * burstForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * torqueForce, ForceMode.Impulse);
            rb.AddForce(Vector3.down * extraGravity, ForceMode.Impulse);

            Destroy(child.gameObject, chunkLifetime);
        }

        Destroy(chunkParent, chunkLifetime + 0.5f);
    }
}
