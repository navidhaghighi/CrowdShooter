using System.Collections.Generic;
using UnityEngine;

public class GateHitBulletHoleSpawner : MonoBehaviour, IGateHitReaction
{
    [Header("Bullet Hole Settings")]
    [SerializeField] private GameObject bulletHolePrefab;
    [SerializeField] private int maxBulletHoles = 10;
    [SerializeField] private Transform parentTransform; // optional override

    [Header("Gate Mesh Reference")]
    [SerializeField] private MeshFilter gateMeshFilter; // assign in inspector
    [SerializeField] private Transform gateTransform;   // assign in inspector

    private Queue<GameObject> bulletHolePool = new Queue<GameObject>();

    public void OnGateHit(Gate gate, Vector3 hitPos, Vector3 normal)
    {
        if (gateMeshFilter == null || gateTransform == null) return;

        Bounds bounds = gateMeshFilter.sharedMesh.bounds;

        Vector3 localOffset = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );

        Vector3 worldPos = gateTransform.TransformPoint(localOffset);
        Vector3 worldNormal = gateTransform.up; // or assign a default outward normal

        SpawnBulletHole(worldPos, worldNormal);
    }

    private void SpawnBulletHole(Vector3 position, Vector3 normal)
    {
        if (bulletHolePrefab == null) return;

        if (bulletHolePool.Count >= maxBulletHoles)
        {
            var old = bulletHolePool.Dequeue();
            Destroy(old);
        }

        Quaternion rotation = Quaternion.LookRotation(normal) * Quaternion.Euler(90f, 0f, 0f);
        var hole = Instantiate(bulletHolePrefab, position, rotation);

        hole.transform.SetParent(parentTransform != null ? parentTransform : transform);
        hole.transform.Rotate(Vector3.forward, Random.Range(0f, 360f));
        hole.transform.position += normal * 0.001f;

        bulletHolePool.Enqueue(hole);
    }
}
