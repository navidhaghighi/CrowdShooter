using System;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewWaveData", menuName = "Game/Wave Data")]
public class WaveData : ScriptableObject
{
    public float startDelay = 1f;

    public List<SpawnTimelineEntry> timeline = new();

    public float GetTotalStrength()
    {
        float total = 0f;

        if (timeline == null) return total;

        foreach (var entry in timeline)
        {
            if (entry.type != SpawnTimelineEntry.EntryType.EnemyGroup) continue;

            foreach (var enemy in entry.enemySpawns)
            {
                if (enemy != null)
                {
                    total += enemy.GetStrength() * enemy.count;
                }
            }
        }

        return total;
    }

}

[System.Serializable]
public class SpawnTimelineEntry
{
    public enum EntryType { GateGroup, EnemyGroup, Spacer }
    public EntryType type;

    [Tooltip("Used for GateGroup only")]
    public List<GateEffectInfo> gateSpawns = new();

    [Tooltip("Used for EnemyGroup only")]
    public List<EnemySpawnInfo> enemySpawns = new();

    [Tooltip("Used for Spacer only")]
    public float spacingZ = 5f;
}




[System.Serializable]
public abstract class SpawnInfo : ScriptableObject
{
    public string waveName;
    public string sectionName;
    public GameObject prefab;
    public int count = 1;
    public Vector3 spawnOffset;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
    public float delayAfter = 0.5f;
    public float beginningDelay = 0f;
}




