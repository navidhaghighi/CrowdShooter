using UnityEngine;

[CreateAssetMenu(fileName = "SpawnableObjectData", menuName = "Game/SpawnableObjectData")]
public class SpawnableObjectData : ScriptableObject
{
    public GameObject prefab;
    public float spawnDelay;
    public float moveSpeed;
    public Vector3 spawnOffset;
    public bool isGate;
}
