using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;

public class CombatUnitManager : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] spawnReactionSources;
    private IUnitSpawnReaction[] spawnReactions;
    public int TotalSoldiers { get; private set; }
    public int TotalHeroes { get; private set; }

    private SoldierGroup soldierGroup = new SoldierGroup();
    public SoldierGroup GetSoldierGroup() => soldierGroup;

    public FormationMover formationMover;
    public static CombatUnitManager Instance;
    private readonly List<CombatUnit> activeUnits = new();

    public Transform[] soldierSpawnPoints;
    public GunDatabase gunDatabase;

    private LevelData currentLevelData;

    private Action<CombatUnit> onSoldierSpawned;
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

        spawnReactions = Array.ConvertAll(spawnReactionSources, x => x as IUnitSpawnReaction);
    }



    public void RegisterSoldierSpawnedAction(Action<CombatUnit> action)
    {
        onSoldierSpawned += action;
    }

    public void StopStrafing()
    {
        foreach (CombatUnit unit in activeUnits)
        {
            if (unit == null) continue;
            unit.StopStrafing();
        }
    }

    public void StrafeUnits(float deltaX)
    {
        foreach (CombatUnit unit in activeUnits)
        {
            if (unit == null) continue;

            if (deltaX > 0)
                unit.StrafeRight();
            else if (deltaX < 0)
                unit.StrafeLeft();
        }
    }
    public void RegisterUnit(CombatUnit unit)
    {
        if (!activeUnits.Contains(unit))
        {
            activeUnits.Add(unit);

            if (unit is Soldier)
                TotalSoldiers++;
            else if (unit is Hero)
                TotalHeroes++;
        }
    }


    public void UnregisterUnit(CombatUnit unit)
    {
        if (activeUnits.Remove(unit))
        {
            if (unit is Soldier soldier)
            {
                TotalSoldiers--;
                soldierGroup.RemoveSoldier(soldier); // ✅ NEW: update internal count
            }
            else if (unit is Hero)
            {
                TotalHeroes--;
            }
        }

        UIManager.Instance.UpdateTroopCount(
            TotalHeroes,
            soldierGroup.visualSoldiers.Count,
            soldierGroup.totalSoldiers
        );
    }



    public List<CombatUnit> GetAllUnits() => activeUnits;


    public void InitializeLevel(LevelData level)
    {
        soldierGroup.Clear();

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
            }
        );
    }

    public void OnGateActivated(GateActivationPayload payload)
    {
        if (payload.gateInfo is MultiplySoldiersInfo || payload.gateInfo is AddLimitedSoldiersInfo)
        {
            if (payload.soldierDelta > 0)
            {
                GameObject soldierPrefab = Resources.Load<GameObject>(currentLevelData.soldierPrefabPath);
                if (soldierPrefab == null)
                {
                    Debug.LogWarning("Soldier prefab not found at path: " + currentLevelData.soldierPrefabPath);
                    return;
                }

                SpawnUnits(
                    new int[payload.soldierDelta],
                    _ => soldierPrefab,
                    (unit, _) =>
                    {
                        var soldier = unit as Soldier;
                        var gunData = gunDatabase.GetGun(soldier.GetGunType());
                        soldier?.Initialize(gunData.type, gunData?.gunPrefab, gunDatabase, OnSoldierDied);
                        onSoldierSpawned?.Invoke(soldier);

                    }
                );
            }
            else if (payload.soldierDelta < 0)
            {
                if (payload.touchedSoldier != null)
                {
                    if (activeUnits.Contains(payload.touchedSoldier))
                    {
                        payload.touchedSoldier.Die();
                        activeUnits.Remove(payload.touchedSoldier);
                    }
                }
                else if (payload.touchedHero != null )
                {
                    int toRemove = -payload.soldierDelta;
                    int removed = 0;

                    for (int i = activeUnits.Count - 1; i >= 0 && removed < toRemove; i--)
                    {
                        var unit = activeUnits[i];
                        if (unit is Soldier)
                        {
                            activeUnits.RemoveAt(i);

                            if (unit != null)
                                unit.Die();

                            removed++;
                        }
                    }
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
        Action<CombatUnit, T> initializer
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

        List<(T data, GameObject prefab)> heroesToSpawn = new();
        List<(T data, GameObject prefab)> soldiersToSpawn = new();

        foreach (var data in unitDataArray)
        {
            if (data == null) continue;
            GameObject prefab = prefabResolver(data);
            if (prefab == null) continue;

            GameObject temp = Instantiate(prefab);
            CombatUnit unit = temp.GetComponent<CombatUnit>();
            bool isHero = unit is Hero;
            DestroyImmediate(temp);

            if (isHero) heroesToSpawn.Add((data, prefab));
            else soldiersToSpawn.Add((data, prefab));
        }

        // 🧠 Track newly spawned hero positions
        List<Vector3> newHeroPositions = new();

        // Spawn heroes
        if (heroesToSpawn.Count > 0)
        {
            int totalHeroes = heroesToSpawn.Count;
            float gridWidth = (columns - 1) * spacing;
            Vector3 heroOffset = new Vector3(gridWidth * 0.5f, 0f, 0f);

            for (int i = 0; i < totalHeroes; i++)
            {
                var (data, prefab) = heroesToSpawn[i];
                int col = i % columns;
                int row = i / columns;
                Vector3 offset = new Vector3(col * spacing, 0f, -row * spacing);
                Vector3 spawnPos = Vector3.zero + offset - heroOffset;

                GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

                CombatUnit unit = obj.GetComponent<CombatUnit>();
                if (unit != null)
                {
                    initializer(unit, data);
                    RegisterUnit(unit);
                    newHeroPositions.Add(unit.transform.position);
                }
                foreach (var reaction in spawnReactions)
                    reaction?.OnUnitSpawn(unit);
            }
        }

        // 🧠 Use all persistent heroes from activeUnits
        List<Vector3> allHeroPositions = activeUnits
            .Where(u => u is Hero)
            .Select(u => u.transform.position)
            .ToList();

        // Spawn soldiers in grid behind heroes
        if (soldiersToSpawn.Count > 0 && allHeroPositions.Count > 0)
        {
            float soldierSpacingZ = 1.5f;
            float gridWidth = (columns - 1) * spacing;
            Vector3 soldierOffset = new Vector3(gridWidth * 0.5f, 0f, 0f);

            int totalToSimulate = soldiersToSpawn.Count;
            int maxVisual = 12;

            soldierGroup.AddToTotal(soldiersToSpawn.Count);


            for (int i = 0; i < soldiersToSpawn.Count; i++)
            {
                var (data, prefab) = soldiersToSpawn[i];

                GameObject obj = Instantiate(prefab);
                CombatUnit unit = obj.GetComponent<CombatUnit>();
                if (unit != null)
                {
                    initializer(unit, data);
                    RegisterUnit(unit);
                    if (unit is Soldier soldier)
                        soldierGroup.RegisterVisual(soldier); // handles hiding if overflow
                    foreach (var reaction in spawnReactions)
                        reaction?.OnUnitSpawn(unit);
                }

            }



        }

        int totalUnits = activeUnits.Count;
        GunType gunType = GunController.Instance.currentGun;

        foreach (var unit in activeUnits)
        {
            if (unit is Soldier soldier)
            {
                soldier.SetGunType(gunType);
            }
        }

        AlignSoldierGridBehindHero(
    maxRows: 3,
    maxCols: 4,
    spacingX: 1f,
    spacingZ: 1.5f,
    horizontalLimit: 6f
);
        UIManager.Instance.UpdateTroopCount(
            TotalHeroes,
            soldierGroup.visualSoldiers.Count,
            soldierGroup.totalSoldiers
        );




    }

    public void AlignSoldierGridBehindHero(int maxRows, int maxCols, float spacingX, float spacingZ, float horizontalLimit)
    {
        var units = GetAllUnits();
        if (units.Count == 0) return;

        CombatUnit hero = units.FirstOrDefault(u => u is Hero);
        if (hero == null) return;

        var soldiers = units.Where(u => u is Soldier).ToList();
        int soldierCount = soldiers.Count;

        int maxVisible = maxRows * maxCols;
        int visibleCount = Mathf.Min(soldierCount, maxVisible);

        float gridWidth = (maxCols - 1) * spacingX;
        Vector3 heroPos = hero.transform.position;
        float safeHeroX = Mathf.Clamp(heroPos.x, -horizontalLimit + gridWidth * 0.5f, horizontalLimit - gridWidth * 0.5f);
        hero.transform.position = new Vector3(safeHeroX, heroPos.y, heroPos.z);

        for (int i = 0; i < soldierCount; i++)
        {
            CombatUnit soldier = soldiers[i];

            if (i < visibleCount)
            {
                int row = i / maxCols;
                int col = i % maxCols;

                float xOffset = (col * spacingX) - (gridWidth * 0.5f);
                float zOffset = -(row + 1) * spacingZ; // always behind hero

                Vector3 newPos = new Vector3(safeHeroX + xOffset, heroPos.y, heroPos.z + zOffset);
                soldier.transform.position = newPos;
            }
            else
            {
                // ✅ Circular fallback around hero
                float radius = 2.5f;
                int overflowIndex = i - visibleCount;
                float angleStep = 30f * Mathf.Deg2Rad; // 12 soldiers per ring
                float angle = angleStep * overflowIndex;

                // ✅ Avoid placing directly in front (±30°)
                if (Mathf.Abs(Mathf.Cos(angle)) > 0.85f)
                    angle += angleStep;

                Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                Vector3 newPos = hero.transform.position + offset;
                soldier.transform.position = newPos;
            }

        }

        Debug.Log($"[SoldierGrid] Hero at {hero.transform.position.x}, {soldierCount} soldiers aligned in {maxRows}x{maxCols} grid.");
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
