using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelWinReward;
    public int baseCoinReward;
    public int coinRewardPerSoldier;
    public int coinRewardPerGate;
    public string levelName;
    public string sceneName;
    public int startingSoldiers;
    public AudioClip backgroundMusic;
    public string soldierPrefabPath = "Combat/Soldiers/DefaultSoldier";
    public PlayableAsset mainMenuCutscene;
    public WaveData waves;
    public float calculatedEnemyStrength;

    [Header("Sequences")]
    public GameObject[] gameplaySequences;   // beginning, gameplay, finale
    public GameObject failSequencePrefab;    // modular fail sequence
    public GameObject winSequencePrefab;     // modular win sequence

    [Header("Planet Info")]
    public PlanetType planetType;


    [ContextMenu("Recalculate Enemy Strength")]
public void RecalculateEnemyStrength()
{
    calculatedEnemyStrength = 0f;

    if (waves == null || waves.timeline == null) return;

    foreach (var entry in waves.timeline)
    {
        if (entry.type != SpawnTimelineEntry.EntryType.EnemyGroup) continue;

        foreach (var enemy in entry.inlineEnemies)
        {
            if (enemy != null)
            {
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
public enum PlanetType
{
    Earth,
    ISS,
    Moon,
    Mars,
    Venus
    // add more if needed
}