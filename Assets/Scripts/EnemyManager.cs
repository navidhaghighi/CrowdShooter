using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public bool levelEnded = false;
    public static EnemyManager Instance;

    public GameObject herdPrefabRoot;

    [Header("Enemy Setup")]
    public List<EnemyHerdController> activeHerds = new();
    private Action onAllEnemiesDied;


    [SerializeField] private MonoBehaviour[] enemyEventReactionSources;
    private IEnemyEvents[] enemyReactions;

    void Awake()
    {
        Instance = this;
        enemyReactions = System.Array.ConvertAll(enemyEventReactionSources, x => x as IEnemyEvents);

    }

    void Update()
    {
        if(levelEnded) return;  
        // ✅ Move each herd forward
        foreach (var herd in activeHerds.ToList())
        {
            if (herd == null || herd.IsEmpty()) continue;
            herd.UpdateMovement(Time.deltaTime);

        }

    }

    // ✅ Spawn a herd instead of individual enemies
    public EnemyHerdController SpawnHerd(EnemySpawnInfo spawnInfo, Vector3 basePos, Transform playerTarget)
    {
        if (spawnInfo.prefab == null)
        {
            Debug.LogWarning("EnemyManager: No enemy prefab assigned.");
            return null;
        }

        // Create herd parent
        GameObject herdGO = Instantiate(herdPrefabRoot);
        herdGO.transform.position = basePos;

        var herdController = herdGO.GetComponent<EnemyHerdController>();
        herdController.Initialize(playerTarget, OnEnemyDied);

        // Fill herd with enemies in grid/rhombus formation
        herdController.SpawnDiamondFormation(spawnInfo);
        activeHerds.Add(herdController);

        return herdController;
    }

    // ✅ Called when an enemy dies inside a herd
    public void OnEnemyDied(EnemyController enemy)
    {
        foreach (var reaction in enemyReactions)
            reaction.OnEnemyKilled(enemy);
        // Find herd that owns this enemy
        foreach (var herd in activeHerds)
        {
            if (herd != null && herd.Contains(enemy))
            {
                herd.RemoveEnemy(enemy);
                enemy.gameObject.SetActive(false); // Deactivate enemy game object
                // If herd is empty, remove it
                if (herd.IsEmpty())
                {
                    activeHerds.Remove(herd);
                    Destroy(herd.gameObject);
                }
                break;
            }
        }

        // ✅ If all herds are gone, trigger callback
        if (activeHerds.Count == 0)
        {
            onAllEnemiesDied?.Invoke();
        }
    }

    public void RegisterAllEnemiesDeadFunction(Action callback)
    {
        onAllEnemiesDied = callback;
    }

    public void OnLevelWon(LevelData level)
    {
        levelEnded = true;
    }

    public void OnLevelFailed(LevelData level)
    {
        levelEnded = true;
    }


}
