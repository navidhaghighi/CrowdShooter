using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [Header("Enemy Setup")]
    public List<EnemyController> activeEnemies = new();
    public EnemySpawnInfo enemyData;
    private Action onAllEnemiesDied;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        foreach (var enemy in activeEnemies)
        {
            if (enemy == null || enemy.IsDead() || enemy.IsInCombat()) continue;

            Vector3 targetDir = enemy.currentTarget.position - enemy.transform.position;
            targetDir.y = 0f;

            Vector3 moveVector = targetDir.normalized * enemy.moveSpeed * Time.deltaTime;
            enemy.ApplyMovement(moveVector);

            float distance = Vector3.Distance(enemy.transform.position, enemy.currentTarget.position);
            if (distance <= enemy.attackRange)
            {
                CombatUnit targetUnit = enemy.currentTarget.GetComponent<CombatUnit>();
                if (targetUnit != null)
                {
                    enemy.StartCoroutine(enemy.CombatRoutine(targetUnit));
                }
            }
        }
    }

    public void SpawnEnemy(SpawnInfo info, Vector3 position, Transform playerTarget)
    {
        if (info.prefab == null)
        {
            Debug.LogWarning("EnemyManager: No enemy prefab assigned.");
            return;
        }

        GameObject obj = Instantiate(info.prefab, position, Quaternion.identity);
        EnemyController enemy = obj.GetComponent<EnemyController>();
        enemy.Initialize(OnEnemyDied);
        enemy.defaultTarget = playerTarget;
        activeEnemies.Add(enemy);

        // ✅ Register enemy as a target
        TargetingSystem2D.RegisterTarget(enemy);
    }

    public void OnEnemyDied(EnemyController enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);

            // ✅ Unregister enemy from targeting system
            TargetingSystem2D.UnregisterTarget(enemy);

            Destroy(enemy.gameObject);
        }

        if (activeEnemies.Count == 0)
        {
            onAllEnemiesDied?.Invoke();
        }
    }

    public void RegisterAllEnemiesDeadFunction(Action callback)
    {
        onAllEnemiesDied = callback;
    }
}
