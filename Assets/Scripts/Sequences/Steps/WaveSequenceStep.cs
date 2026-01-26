using UnityEngine;

public class WaveSequenceStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private LevelData levelData;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        waveSpawner.StartWaves(levelData, OnWavesSpawned);
        IsSuccessful = true;
        IsFinished = true;
    }

    private void OnWavesSpawned()
    {
        // ✅ Waves spawned successfully

    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
