using UnityEngine;
using System.Collections.Generic;
using System;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemy Setup")]

    public List<EnemyController> activeEnemies = new List<EnemyController>();
    public EnemySpawnInfo enemyData;
    private Action onAllEnemiesDied;

    public void SpawnEnemy(SpawnInfo info, Vector3 position, Transform playerTarget)
    {
        GameObject prefabToUse = info.prefab ;
        if (prefabToUse == null)
        {
            Debug.LogWarning("EnemyManager: No enemy prefab assigned.");
            return;
        }

        GameObject obj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation);
        var enemy = obj.GetComponent<EnemyController>();
        //enemy.SetTarget(playerTarget.gameObject);
        //enemy.SetData(enemyData);
        enemy.Initialize(OnEnemyDied);
        activeEnemies.Add(enemy);
    }

    public void OnEnemyDied(EnemyController enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            Destroy(enemy.gameObject);
        }
        if (activeEnemies.Count == 0)
        {
            OnAllEnemiesDied();
        }
    }

    public void RegisterAllEnemiesDeadFunction(Action onAllEnemiesDied)
    {
        this.onAllEnemiesDied = onAllEnemiesDied;
    }

    private void OnAllEnemiesDied()
    {
        onAllEnemiesDied?.Invoke();
    }



}
