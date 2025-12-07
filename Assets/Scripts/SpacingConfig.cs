using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "SpacingConfig", menuName = "Configs/SpacingConfig")]
public class SpacingConfig : ScriptableObject
{
    public int unitGridColumns;
    public float unitGridSpacing;

    public float enemySpawnY = 0f;
    public float gateSpawnY = 0f;
    public List<SpawnSection> spawnSections = new List<SpawnSection>();
}

[System.Serializable]
public class SpawnSection
{
    public int columns;
    public string name; // "Left", "Center", "Right"
    public Vector2 xRange; // e.g. (0, 2), (3, 10), (12, 14)
    public int maxUnits;   // e.g. 1 for gates, 5 for enemies
    public Vector3 spacing; // e.g. (1.5, 0, 1.5)
}