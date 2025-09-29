using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveController : MonoBehaviour
{
    public Transform spawnOrigin; // Usually ahead of the player
    public List<WaveData> waveAssets; // Drag ScriptableObjects here
    private int currentWave = 0;

    public void StartWaves()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        while (currentWave < waveAssets.Count)
        {
            WaveData wave = waveAssets[currentWave];
            yield return new WaitForSeconds(wave.startDelay);

            foreach (var spawn in wave.spawns)
            {
                if (spawn.type == SpawnInfo.SpawnType.Enemy)
                {
                    for (int i = 0; i < spawn.count; i++)
                    {
                        int row = i / spawn.columns;
                        int col = i % spawn.columns;

                        Vector3 offset = spawn.spawnOffset + new Vector3(col * spawn.spacing.x, 0f, row * spawn.spacing.z);
                        Vector3 spawnPos = spawnOrigin.position + offset;

                        Instantiate(spawn.prefab, spawnPos, Quaternion.identity);
                    }
                }
                else
                {
                    Vector3 spawnPos = spawnOrigin.position + spawn.spawnOffset;
                    Instantiate(spawn.prefab, spawnPos, Quaternion.identity);
                }

                yield return new WaitForSeconds(spawn.delayAfter);
            }

            currentWave++;
        }
    }
}
