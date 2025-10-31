using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public string sceneName;
    public int startingSoldiers;
    public List<SpawnSection> spawnSections = new List<SpawnSection>();
    public AudioClip backgroundMusic;
    public float enemySpawnY = 0f;
    public float gateSpawnY = 0f;
    public string soldierPrefabPath = "Combat/Soldiers/DefaultSoldier";
    public int unitGridColumns;
    public float unitGridSpacing;
    public PlayableAsset mainMenuCutscene;
    public WaveData waves;
    public float calculatedEnemyStrength;





[ContextMenu("Recalculate Enemy Strength")]
public void RecalculateEnemyStrength()
{
    calculatedEnemyStrength = 0f;

    if (waves == null || waves.timeline == null) return;

    foreach (var entry in waves.timeline)
    {
        if (entry.type != SpawnTimelineEntry.EntryType.EnemyGroup) continue;

        foreach (var enemy in entry.enemySpawns)
        {
            if (enemy != null)
            {
                calculatedEnemyStrength += enemy.GetStrength() * enemy.count;
            }
        }
    }

#if UNITY_EDITOR
    EditorUtility.SetDirty(this); // Marks asset as modified
#endif
}



public float GetEnemyStrength()
    {
        if (waves != null)
        {
            return waves.GetTotalStrength();
        }
        return 0f;
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(LevelData))]
public class LevelDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        LevelData level = (LevelData)target;
        Debug.Log("Caluclating enemy strength");    
        if (GUILayout.Button("Recalculate Enemy Strength"))
        {
            level.RecalculateEnemyStrength();
        }

        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Calculated Enemy Strength", level.calculatedEnemyStrength.ToString("F1"));
    }
}
#endif


[System.Serializable]
public class SpawnSection
{
    public int columns;
    public string name; // "Left", "Center", "Right"
    public Vector2 xRange; // e.g. (0, 2), (3, 10), (12, 14)
    public int maxUnits;   // e.g. 1 for gates, 5 for enemies
    public Vector3 spacing; // e.g. (1.5, 0, 1.5)
}


