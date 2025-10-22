using System;
using System.Collections.Generic;
using UnityEngine;

public class CombatUnitManager : MonoBehaviour
{

    public static CombatUnitManager Instance;
    private readonly List<CombatUnit> activeUnits = new();

    public Transform[] soldierSpawnPoints;
    public Transform formationRoot;
    public GunDatabase gunDatabase;

    private LevelData currentLevelData;
    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void RegisterUnit(CombatUnit unit)
    {
        if (!activeUnits.Contains(unit))
            activeUnits.Add(unit);
    }

    public void UnregisterUnit(CombatUnit unit)
    {
        if (activeUnits.Contains(unit))
            activeUnits.Remove(unit);
    }

    public List<CombatUnit> GetAllUnits() => activeUnits;


    public void InitializeLevel(LevelData level)
    {
        currentLevelData = level;   
        GameObject soldierPrefab = Resources.Load<GameObject>(level.soldierPrefabPath);
        if (soldierPrefab == null)
        {
            Debug.LogWarning($"Soldier prefab not found at path: {level.soldierPrefabPath}");
            return;
        }
        if(level.startingSoldiers <= 0)
        {
            Debug.Log("No starting soldiers to spawn.");
            return;
        }
        SpawnUnits(
            new int[level.startingSoldiers],
            _ => soldierPrefab,
            (unit, _) =>
            {
                var soldier = unit as Soldier;
                var gunData = gunDatabase.GetGun(soldier.GetGunType());
                soldier?.Initialize(gunData.type, gunData?.gunPrefab, gunDatabase, OnSoldierDied);
                soldier.isStartingSoldier = true;
            },
            formationRoot
        );
    }

    public void OnGateActivated(GateEffectInfo effectInfo, int effectValue)
    {
        if (effectInfo is MultiplySoldiersInfo || effectInfo is AddLimitedSoldiersInfo)
        {
            if (effectValue > 0)
            {
                GameObject soldierPrefab = Resources.Load<GameObject>(currentLevelData.soldierPrefabPath);
                if (soldierPrefab == null)
                {
                    Debug.LogWarning("Soldier prefab not found at path: " + currentLevelData.soldierPrefabPath);
                    return;
                }

                SpawnUnits(
                    new int[effectValue],
                    _ => soldierPrefab,
                    (unit, _) =>
                    {
                        var soldier = unit as Soldier;
                        var gunData = gunDatabase.GetGun(soldier.GetGunType());
                        soldier?.Initialize(gunData.type, gunData?.gunPrefab, gunDatabase, OnSoldierDied);
                    },
                    formationRoot
                );
            }
            else if (effectValue < 0)
            {
                int toRemove = Math.Min(-effectValue, activeUnits.Count);
                for (int i = 0; i < toRemove; i++)
                {
                    var unit = activeUnits[activeUnits.Count - 1];
                    if (unit != null)
                    {
                        unit.gameObject.SetActive(false);
                    }
                    activeUnits.RemoveAt(activeUnits.Count - 1);
                }
            }
        }
    }

    public void OnSoldierDied(CombatUnit soldier)
    {
        UnregisterUnit(soldier);
    }


    /// <summary>
    /// Generalized spawn method for any CombatUnit prefab.
    /// </summary>
    private int lastHeroRows = 0;

    public void SpawnUnits<T>(
        T[] unitDataArray,
        Func<T, GameObject> prefabResolver,
        Action<CombatUnit, T> initializer,
        Transform parent
    )
    {
        if (currentLevelData == null)
        {
            Debug.LogWarning("CombatUnitManager: LevelData not set.");
            return;
        }

        int columns = currentLevelData.unitGridColumns;
        float spacing = currentLevelData.unitGridSpacing;

        Debug.Log($"Spawning units with columns: {columns}, spacing: {spacing}");

        List<(T data, GameObject prefab)> heroes = new();
        List<(T data, GameObject prefab)> soldiers = new();

        foreach (var data in unitDataArray)
        {
            if (data == null) continue;
            GameObject prefab = prefabResolver(data);
            if (prefab == null) continue;

            GameObject temp = Instantiate(prefab);
            CombatUnit unit = temp.GetComponent<CombatUnit>();
            bool isHero = unit is Hero;
            DestroyImmediate(temp);

            if (isHero) heroes.Add((data, prefab));
            else soldiers.Add((data, prefab));
        }


        int existingRows = Mathf.CeilToInt((float)activeUnits.Count / columns);
        int existingCols = activeUnits.Count % columns;
        Vector3 existingOffset = new Vector3(0f, 0f, -existingRows * spacing);
        float gridWidth = (columns - 1) * spacing;

        // Spawn heroes
        if (heroes.Count > 0)
        {
            int totalHeroes = heroes.Count;
            lastHeroRows = Mathf.CeilToInt((float)totalHeroes / columns);
            float heroDepth = (lastHeroRows - 1) * spacing;
            Vector3 heroOffset = new Vector3(gridWidth * 0.5f, 0f, heroDepth * 0.5f);

            for (int i = 0; i < totalHeroes; i++)
            {
                var (data, prefab) = heroes[i];
                Vector3 spawnPos;

                if (totalHeroes == 1)
                {
                    spawnPos = parent.position + new Vector3(0f, 0f, existingOffset.z);
                }
                else
                {
                    int row = i / columns;
                    int col = i % columns;
                    Vector3 offset = new Vector3(col * spacing, 0f, -row * spacing);
                    spawnPos = parent.position + offset - heroOffset + existingOffset;
                }

                Debug.Log($"Hero {i} spawnPos: {spawnPos}");
                GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity, parent);
                CombatUnit unit = obj.GetComponent<CombatUnit>();
                if (unit != null)
                {
                    initializer(unit, data);
                    RegisterUnit(unit);
                }
            }
        }

        // Spawn soldiers behind heroes
        if (soldiers.Count > 0)
        {
            int totalSoldiers = soldiers.Count;
            int soldierRows = Mathf.CeilToInt((float)totalSoldiers / columns);
            float soldierDepth = (soldierRows - 1) * spacing;
            Vector3 soldierOffset = new Vector3(gridWidth * 0.5f, 0f, soldierDepth * 0.5f);

            // Shift soldiers further back in Z beyond hero rows
            float heroDepthZ = lastHeroRows * spacing;
            Vector3 soldierStartZ = new Vector3(0f, 0f, existingOffset.z - heroDepthZ - spacing);

            Debug.Log($"Spawning soldiers with startZ: {soldierStartZ.z}");

            for (int i = 0; i < totalSoldiers; i++)
            {
                var (data, prefab) = soldiers[i];
                int row = i / columns;
                int col = i % columns;

                int adjustedCol = (row == 0) ? col + existingCols : col;
                Vector3 offset = new Vector3(adjustedCol * spacing, 0f, -row * spacing);
                Vector3 spawnPos = parent.position + offset - soldierOffset + soldierStartZ;

                GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity, parent);
                CombatUnit unit = obj.GetComponent<CombatUnit>();
                if (unit != null)
                {
                    initializer(unit, data);
                    RegisterUnit(unit);
                }
            }
        }
    }











    public void ClearAll()
    {
        for (int i = activeUnits.Count - 1; i >= 0; i--)
        {
            CombatUnit unit = activeUnits[i];
            if (unit != null)
            {
               unit. gameObject.SetActive(false);
            }
        }
        activeUnits.Clear();
    }

}
