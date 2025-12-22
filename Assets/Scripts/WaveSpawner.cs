using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using static EnemyController;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner Instance;
    [SerializeField]
    private SpacingConfig spacingConfig;
    private LevelData currentLevelData;
    private Transform spawnOrigin;

    private float gateSpacingX = 3.5f;

    [Header("Spawn Settings")]
    public float initialZ = 0f;
    public float slotSpacingZ = 5f;

    private GameObject playerPosition;
    private GateManager gateManager;
    private EnemyManager enemyManager;


    public Action onAllWavesDone;

    private void Awake()
    {
        Instance = this;
    }

    public void StartWaves(LevelData levelData, Action onAllWavesDone)
    {
        currentLevelData = levelData;
        playerPosition = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.gameObject;
        spawnOrigin = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.spawnOriginKey);
        gateManager = LevelContext.Instance.GetObject<GateManager>(ContextObjectKeys.gateManagerKey);
        enemyManager = LevelContext.Instance.GetObject<EnemyManager>(ContextObjectKeys.enemyManagerKey);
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
                    yield return StartCoroutine(SpawnGateGroup(entry.inlineGates, currentZ));
                    currentZ += slotSpacingZ;
                    break;

                case SpawnTimelineEntry.EntryType.EnemyGroup:
                    yield return StartCoroutine(SpawnEnemyGroup(entry.inlineEnemies, currentZ));
                    currentZ += slotSpacingZ;
                    break;
            }

        }

        onAllWavesDone?.Invoke();
    }
    IEnumerator SpawnGateGroup(List<InlineGateEffect> gates, float baseZ)
    {
        foreach (var spawn in gates)
        {
            if (!Application.isPlaying) continue;

            Vector3 spawnPos;

            switch (spawn.layoutType)
            {
                case GateLayoutType.FullWidth:
                    float fullMin = spacingConfig.spawnSections.Min(s => s.xRange.x);
                    float fullMax = spacingConfig.spawnSections.Max(s => s.xRange.y);
                    float fullCenter = (fullMin + fullMax) * 0.5f;
                    float laneWidth = fullMax - fullMin;

                    spawn.calculatedLaneWidth = laneWidth;

                    spawnPos = new Vector3(fullCenter, spacingConfig.gateSpawnY, baseZ);
                    break;

                case GateLayoutType.Auto:
                default:
                    // Use section index
                    int index = gates.IndexOf(spawn);
                    //spawn.section = (SpawnSectionType)Mathf.Clamp(index, 0, 2);

                    var sectionData = spacingConfig.spawnSections.Find(s => s.name == spawn.section.ToString());
                    if (sectionData == null) continue;

                    float centerX = (sectionData.xRange.x + sectionData.xRange.y) * 0.5f;
                    spawnPos = new Vector3(centerX, spacingConfig.gateSpawnY, baseZ);
                    break;
            }

            // Call your new inline spawn method
            gateManager.SpawnInlineGate(spawn, spawnPos, playerPosition.transform);
        }

        yield return null;
    }


    IEnumerator SpawnEnemyGroup(List<InlineEnemySpawn> enemySpawns, float baseZ)
    {
        foreach (var spawn in enemySpawns)
        {
            // Respect per‑spawn delay
            yield return new WaitForSeconds(0.1f);

            // Look up section data by enum name
            var sectionData = spacingConfig.spawnSections.Find(
                s => string.Equals(s.name, spawn.section.ToString(), System.StringComparison.OrdinalIgnoreCase)
            );

            if (sectionData == null)
            {
                Debug.LogWarning($"No spawn section found for enemy section: {spawn.section}");
                continue;
            }

            // Pick X position in the middle of the section’s range
            float midX = (sectionData.xRange.x + sectionData.xRange.y) * 0.5f;

            Vector3 herdPos = new Vector3(
                midX,
                spacingConfig.enemySpawnY,
                baseZ + spawn.spawnOffset.z
            );

            // Spawn herd instead of individual enemies
            var herd = enemyManager.SpawnHerd(spawn, herdPos, playerPosition.transform);

            // Optional: update herd label
            herd?.UpdateLabel();
        }
        yield return null;
    }


}
