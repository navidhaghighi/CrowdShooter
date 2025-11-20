using UnityEngine;

[ExecuteAlways] // Runs in Play Mode and Edit Mode
public class ChunkSpawner : MonoBehaviour
{
    [Header("Chunk Prefabs")]
    [SerializeField] private GameObject[] chunkPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private int chunkCount = 5;
    [SerializeField] private Vector3 spawnArea = new Vector3(1f, 1f, 1f);

    [Header("Randomization Settings")]
    [SerializeField] private Vector3 rotationRange = new Vector3(45f, 45f, 45f);
    [SerializeField] private Vector2 scaleRange = new Vector2(0.8f, 1.2f);

    // Called whenever inspector values change
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            ClearChildren();
            SpawnChunks();
        }
    }

    private void ClearChildren()
    {
        // Remove previously spawned chunks in Edit Mode
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            // DestroyImmediate is required in Edit Mode
            DestroyImmediate(transform.GetChild(i).gameObject);
#else
            Destroy(transform.GetChild(i).gameObject);
#endif
        }
    }

    private void SpawnChunks()
    {
        if (chunkPrefabs == null || chunkPrefabs.Length == 0)
        {
            Debug.LogWarning("No chunk prefabs assigned!");
            return;
        }

        for (int i = 0; i < chunkCount; i++)
        {
            // Pick a random prefab
            GameObject prefab = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];

            // Random position offset
            Vector3 offset = new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                Random.Range(-spawnArea.y, spawnArea.y),
                Random.Range(-spawnArea.z, spawnArea.z)
            );

            // Instantiate in Edit Mode
            GameObject chunk = Instantiate(prefab, transform.position + offset, Quaternion.identity, transform);

            // Random rotation
            Vector3 randomRot = new Vector3(
                Random.Range(-rotationRange.x, rotationRange.x),
                Random.Range(-rotationRange.y, rotationRange.y),
                Random.Range(-rotationRange.z, rotationRange.z)
            );
            chunk.transform.localRotation = Quaternion.Euler(randomRot);

            // Random scale
            float scaleFactor = Random.Range(scaleRange.x, scaleRange.y);
            chunk.transform.localScale *= scaleFactor;
        }
    }
}
