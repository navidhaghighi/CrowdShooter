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
        int count = activeEnemies.Count;
        if (count == 0) return;

        for (int i = 0; i < count; i++)
        {
            var enemy = activeEnemies[i];
            if (enemy == null || enemy.IsDead() || enemy.IsMovementLocked() || enemy.HasReachedTargetZ()) continue;

            Transform target = enemy.GetTarget();
            if (target == null) continue;

            float zDistance = target.position.z - enemy.transform.position.z;
            if (Mathf.Abs(zDistance) <= enemy.detonationRange)
            {
                // ✅ Close enough — let enemy handle bomb logic
                continue;
            }

            // ✅ Move only along Z axis
            Vector3 moveDir = new Vector3(0f, 0f, Mathf.Sign(zDistance));
            Vector3 moveVector = moveDir * enemy.moveSpeed * Time.deltaTime;
            enemy.ApplyMovement(moveVector);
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
