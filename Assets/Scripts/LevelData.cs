using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public string sceneName;
    public int startingSoldiers;
    public GameObject[] gatePrefabs;
    public GameObject[] enemyPrefabs;
    public List<SpawnSection> spawnSections = new List<SpawnSection>();

    public GameObject environmentPrefab;
    public AudioClip backgroundMusic;
    public float enemySpawnY = 0f;
    public float gateSpawnY = 0f;

}
[System.Serializable]
public class SpawnSection
{
    public string name; // "Left", "Center", "Right"
    public Vector2 xRange; // e.g. (0, 2), (3, 10), (12, 14)
    public int maxUnits;   // e.g. 1 for gates, 5 for enemies
}


