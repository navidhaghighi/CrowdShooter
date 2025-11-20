using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static EnemyController;
using Random = UnityEngine.Random;

public class WaveController : MonoBehaviour
{
    private LevelData currentLevelData;
    public Transform spawnOrigin;

    private float gateSpacingX = 3.5f;

    [Header("Spawn Settings")]
    public float initialZ = 0f;
    public float slotSpacingZ = 5f;

    public GameObject playerPosition;
    public CombatUnitManager combatUnitManager;
    public GateManager gateManager;
    public EnemyManager enemyManager;


    public Action onAllWavesDone;

    public void StartWaves(LevelData levelData, Action onAllWavesDone)
    {
        this.currentLevelData = levelData;
        this.onAllWavesDone = onAllWavesDone;
        StartCoroutine(ProcessTimeline(levelData.waves.timeline));
    }

    IEnumerator ProcessTimeline(List<SpawnTimelineEntry> timeline)
    {
        float currentZ = spawnOrigin.position.z + initialZ;

        foreach (var entry in timeline)
        {
            switch (entry.type)
            {
                case SpawnTimelineEntry.EntryType.Spacer:
                    currentZ += entry.spacingZ;
                    break;

                case SpawnTimelineEntry.EntryType.GateGroup:
                    yield return StartCoroutine(SpawnGateGroup(entry.gateSpawns, currentZ));
                    currentZ += slotSpacingZ;
                    break;

                case SpawnTimelineEntry.EntryType.EnemyGroup:
                    yield return StartCoroutine(SpawnEnemyGroup(entry.enemySpawns, currentZ));
                    currentZ += slotSpacingZ;
                    break;
            }

        }

        onAllWavesDone?.Invoke();
    }

    IEnumerator SpawnGateGroup(List<GateEffectInfo> gateSpawns, float baseZ)
    {
        for (int i = 0; i < gateSpawns.Count; i++)
        {
            var spawn = gateSpawns[i];
            var section = currentLevelData.spawnSections.Find(s => s.name == spawn.sectionName);

            if (section == null)
            {
                Debug.LogWarning($"No spawn section found for gate section: {spawn.sectionName}");
                continue;
            }

            float centerX = (section.xRange.x + section.xRange.y) * 0.5f;
            float x = centerX;
            float z = baseZ;

            Vector3 spawnPos = new Vector3(x, currentLevelData.gateSpawnY, z);

            gateManager.SpawnGate(spawn, spawnPos, playerPosition.transform);
        }

        yield return null; // optional: wait one frame after all gates are spawned
    }


    IEnumerator SpawnEnemyGroup(List<EnemySpawnInfo> enemySpawns, float baseZ)
    {
        foreach (var spawn in enemySpawns)
        {
            yield return new WaitForSeconds(spawn.beginningDelay);

            var section = currentLevelData.spawnSections.Find(s => s.name == spawn.sectionName);
            if (section == null)
            {
                Debug.LogWarning($"No spawn section found for enemy section: {spawn.sectionName}");
                continue;
            }

            // ✅ Pick X position in the middle of the section’s range
            float midX = (section.xRange.x + section.xRange.y) * 0.5f;

            Vector3 herdPos = new Vector3(midX, currentLevelData.enemySpawnY, baseZ + spawn.spawnOffset.z);

            // ✅ Spawn herd instead of individual enemies
            var herd = enemyManager.SpawnHerd(spawn, herdPos, playerPosition.transform);

            // ✅ Optional: update herd label
            herd?.UpdateLabel();
        }

    }

}
