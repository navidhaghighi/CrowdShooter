using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using System;

public class WaveController : MonoBehaviour
{
    public LevelData currentLevelData;
    public Transform spawnOrigin;
    public List<WaveData> waveAssets;
    private int currentWave = 0;

    public GameObject playerPosition;
    public CombatUnitManager combatUnitManager;
    public GateManager gateManager;
    public EnemyManager enemyManager;

    [Header("Gate Activation Routing")]
    public UnityEvent<GateEffectInfo, int> onGateActivated;

    private List<SpawnSection> spawnSections;
    public Action onAllWavesDone;

    public void StartWaves(List<SpawnSection> spawnSections,Action onAllWavesDone)
    {
        this.onAllWavesDone = onAllWavesDone;
        this.spawnSections = spawnSections;
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        while (currentWave < waveAssets.Count)
        {
            WaveData wave = waveAssets[currentWave];
            yield return new WaitForSeconds(wave.startDelay);

            // Start both spawns concurrently
            StartCoroutine(SpawnGates(wave.gateWaves));
            StartCoroutine(SpawnEnemies(wave.EnemyWaves));

            currentWave++;
        }
        onAllWavesDone?.Invoke();
    }

    IEnumerator SpawnGates(List<GateEffectInfo> gateSpawns)
    {
        foreach (var spawn in gateSpawns)
        {
            var section = currentLevelData.spawnSections.Find(s => s.name == spawn.sectionName);
            if (section == null)
            {
                Debug.LogWarning($"No spawn section found for gate section: {spawn.sectionName}");
                continue;
            }

            int columns = Mathf.Min(section.columns, section.maxUnits);
            float totalWidth = (columns - 1) * section.spacing.x;
            float centerX = (section.xRange.x + section.xRange.y) * 0.5f;


            float x = centerX;
            float z = spawnOrigin.position.z;
            Vector3 spawnPos = new Vector3(x, currentLevelData.gateSpawnY, z);

            gateManager.SpawnGate(spawn, spawnPos, playerPosition.transform, (GateEffectInfo info, int gateDetail) =>
            {
                onGateActivated?.Invoke(info, gateDetail);
            });

            yield return new WaitForSeconds(spawn.delayAfter);
        }
    }

    IEnumerator SpawnEnemies(List<EnemySpawnInfo> enemySpawns)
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
                float z = spawnOrigin.position.z + spawn.spawnOffset.z + row * spawn.spacing.z;
                Vector3 spawnPos = new Vector3(x, currentLevelData.enemySpawnY, z);

                enemyManager.SpawnEnemy(spawn, spawnPos, playerPosition.transform);

                yield return new WaitForSeconds(spawn.delayAfter);
            }
        }
    }
}
