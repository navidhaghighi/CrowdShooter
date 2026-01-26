using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : MonoBehaviour,IHerdEffectReaction
{
    public bool levelEnded = false;
    public static EnemyManager Instance;

    public GameObject herdPrefabRoot;

    [Header("Enemy Setup")]
    public List<EnemyHerdController> activeHerds = new();
    private Action onAllEnemiesDied;

    [SerializeField] private MonoBehaviour[] enemyEventReactionSources;
    private IEnemyEvents[] enemyReactions;

    [Header("Reward Reactions")]
    [SerializeField] private MonoBehaviour[] herdClearedReactionSources;
    private IHerdClearedReaction[] herdClearedReactions;

    void Awake()
    {
        Instance = this;
        enemyReactions = System.Array.ConvertAll(enemyEventReactionSources, x => x as IEnemyEvents);
        herdClearedReactions = System.Array.ConvertAll(herdClearedReactionSources, x => x as IHerdClearedReaction);
    }

    void Update()
    {
        if (levelEnded) return;

        // Move each herd forward
        foreach (var herd in activeHerds.ToList())
        {
            if (herd == null || herd.IsEmpty()) continue;
            herd.UpdateMovement(Time.deltaTime);
        }
    }

    public void ApplyStatusEffectToAll(GunEffectType effect)
    {
        foreach (var herd in activeHerds)
        {
            foreach (var enemy in herd.enemies)
            {
                if (enemy != null && !enemy.IsDead())
                    enemy.ApplyStatusEffect(effect);
            }
        }
    }

    public void RemoveStatusEffectFromAll(GunEffectType effect)
    {
        foreach (var herd in activeHerds)
        {
            foreach (var enemy in herd.enemies)
            {
                if (enemy != null && !enemy.IsDead()&&enemy.gameObject.activeInHierarchy)
                    enemy.RemoveStatusEffect(effect);
            }
        }
    }

    public void ResetSpeed()
    {
        foreach (var herd in activeHerds)
            herd?.ResetSpeed();
    }
    public void RemoveAllEnemies()
    {
        foreach (var herd in activeHerds)
        {
            if (herd != null)
            {
                foreach (var item in herd.enemies)
                {
                    TargetingSystem2D.UnregisterTarget(item);   
                    Destroy(item);
                }
                herd.gameObject.SetActive(false);
            }
        }
        activeHerds.Clear();
    }

    // Spawn a herd instead of individual enemies
    public EnemyHerdController SpawnHerd(InlineEnemySpawn spawnInfo, Vector3 basePos, Transform playerTarget)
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

    // Called when an enemy dies inside a herd
    public void OnEnemyDied(EnemyController enemy)
    {
        foreach (var reaction in enemyReactions)
            reaction?.OnEnemyKilled(enemy);

        // Find herd that owns this enemy
        foreach (var herd in activeHerds)
        {
            if (herd != null && herd.Contains(enemy))
            {
                herd.RemoveEnemy(enemy);

                // Start coroutine to deactivate after delay
                StartCoroutine(DeactivateEnemyAfterDelay(enemy));

                // If herd is empty, remove it and notify reward systems
                if (herd.IsEmpty())
                {
                    activeHerds.Remove(herd);

                    foreach (var reward in herdClearedReactions)
                        reward?.OnHerdCleared(herd);

                    Destroy(herd.gameObject);
                }
                break;
            }
        }

        // If all herds are gone, trigger callback
        if (activeHerds.Count == 0)
        {
            onAllEnemiesDied?.Invoke();
        }
    }

    private IEnumerator DeactivateEnemyAfterDelay(EnemyController enemy)
    {
        yield return new WaitForSeconds(2);
        if (enemy != null)
        {
            enemy.gameObject.SetActive(false);
        }
    }

    public void RegisterAllEnemiesDeadFunction(Action callback)
    {
        onAllEnemiesDied = callback;
    }

    public void OnEffectActivated(IHerdEffect effect, EnemyHerdController herd)
    {
        var effectType = GunEffectUtility. ParseEffectType(effect.EffectName);
        herd.ApplyEffectToAll(effect);
    }

    public void OnEffectExpired(IHerdEffect effect, EnemyHerdController herd)
    {
        var effectType = GunEffectUtility.ParseEffectType(effect.EffectName);
        herd.RemoveEffectFromAll(effectType);
    }


    // ✅ New function: globally set herd speed
    public void SetSpeed(float newSpeed)
    {
        foreach (var herd in activeHerds)
        {
            if (herd != null)
            {
                herd.SetSpeed(newSpeed); // assumes EnemyHerdController has SetSpeed()
            }
        }
    }


}

// Interface for herd-cleared rewards
public interface IHerdClearedReaction
{
    void OnHerdCleared(EnemyHerdController herd);
}