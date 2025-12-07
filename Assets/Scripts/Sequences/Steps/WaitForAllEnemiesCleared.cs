using System;
using UnityEngine;

public class WaitForEnemiesClearedStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string enemyManagerKey = ContextObjectKeys.enemyManagerKey;

    private EnemyManager enemyManager;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        enemyManager = LevelContext.Instance.GetObject<EnemyManager>(enemyManagerKey);
        if (enemyManager == null)
        {
            Debug.LogWarning("WaitForEnemiesClearedStep: EnemyManager not found!");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        // ✅ Register callback when all enemies are dead
        enemyManager.RegisterAllEnemiesDeadFunction(OnAllEnemiesDead);
    }

    private void OnAllEnemiesDead()
    {
        Debug.Log("All enemies cleared!");
        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
