using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    public int startingSoldiers;
    public GameObject[] gatePrefabs;
    public Vector3[] gatePositions;

    public GameObject[] enemyPrefabs;
    public Vector3[] enemySpawnPoints;

    public GameObject environmentPrefab;
    public AudioClip backgroundMusic;
}
