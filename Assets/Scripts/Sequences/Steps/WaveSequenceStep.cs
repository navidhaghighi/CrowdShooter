using UnityEngine;

public class WaveSequenceStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private LevelData levelData;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        waveSpawner.StartWaves(levelData, OnWavesSpawned);
    }

    private void OnWavesSpawned()
    {
        // ✅ Waves spawned successfully
        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
