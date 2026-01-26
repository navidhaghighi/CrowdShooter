using System.Collections.Generic;
using UnityEngine;

public class EnemyPoolWarmStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private WaveData waveData;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [Tooltip("Extra buffer factor to avoid fallback instantiation spikes.")]
    [Range(1f, 2f)]
    public float headroomFactor = 1.1f;

    public void Run()
    {
        try
        {
            if (waveData == null)
            {
                Debug.LogError("EnemyPoolWarmStep: No WaveData assigned.");
                IsSuccessful = false;
                return;
            }

            // Get prefab counts from wave data
            Dictionary<GameObject, int> counts = waveData.GetEnemyPrefabCounts();

            foreach (var kvp in counts)
            {
                GameObject prefab = kvp.Key;
                int required = kvp.Value;
                int warmCount = Mathf.CeilToInt(required * headroomFactor);

                EnemyPool.Instance.WarmPool(prefab, warmCount);
                Debug.Log($"Prewarmed {warmCount} enemies for prefab {prefab.name}");
            }

            IsSuccessful = true;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"EnemyPoolWarmStep failed: {ex.Message}");
            IsSuccessful = false;
        }
        finally
        {
            IsFinished = true;
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}