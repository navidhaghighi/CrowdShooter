using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using System;

public class WaveController : MonoBehaviour
{
    private LevelData currentLevelData;
    public Transform spawnOrigin;

    private float gateSpacingX=3.5f;

    [Header("Spawn Settings")]
    public float initialZ = 0f;
    public float slotSpacingZ = 5f;

    public GameObject playerPosition;
    public CombatUnitManager combatUnitManager;
    public GateManager gateManager;
    public EnemyManager enemyManager;

    [Header("Gate Activation Routing")]
    public UnityEvent<GateActivationPayload> onGateActivated;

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

            gateManager.SpawnGate(spawn, spawnPos, playerPosition.transform, (GateActivationPayload payload) =>
            {
                onGateActivated?.Invoke(payload);
            });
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

            int columns = Mathf.Min(spawn.columns, section.maxUnits);
            int rows = Mathf.CeilToInt((float)spawn.count / columns);
            float totalWidth = (columns - 1) * spawn.spacing.x;
            float centerX = (section.xRange.x + section.xRange.y) * 0.5f;
            float startX = centerX - totalWidth * 0.5f;

            for (int i = 0; i < spawn.count; i++)
            {
                int row = i / columns;
                int col = i % columns;

                float x = startX + col * spawn.spacing.x;
                float z = baseZ + spawn.spawnOffset.z + row * spawn.spacing.z;

                Vector3 spawnPos = new Vector3(x, currentLevelData.enemySpawnY, z);

                enemyManager.SpawnEnemy(spawn as EnemySpawnInfo, spawnPos, playerPosition.transform);
            }

        }
        yield return null; // optional: wait one frame after all enemies are spawned
    }
}
