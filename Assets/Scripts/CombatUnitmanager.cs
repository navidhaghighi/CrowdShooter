using System;
using System.Collections.Generic;
using UnityEngine;

public class CombatUnitManager : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] spawnReactionSources;
    private IUnitSpawnReaction[] spawnReactions;

    [SerializeField] private MonoBehaviour[] gateChangeSoldiersReactionSources;
    private IOnGateChangedSoldiers[] gateChangedSoldiersReactions;

    public SoldierHerdController soldierHerd;
    public static CombatUnitManager Instance;

    public GunDatabase gunDatabase;
    public LevelData currentLevelData;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        spawnReactions = Array.ConvertAll(spawnReactionSources, x => x as IUnitSpawnReaction);
        gateChangedSoldiersReactions = Array.ConvertAll(gateChangeSoldiersReactionSources, x => x as IOnGateChangedSoldiers);

        if (soldierHerd == null)
        {
            GameObject herdObj = new GameObject("SoldierHerd");
            soldierHerd = herdObj.AddComponent<SoldierHerdController>();
        }
    }

    public List<CombatUnit> GetAllUnits()
    {
        if (soldierHerd != null)
        {
            // Upcast soldiers to CombatUnit
            return new List<CombatUnit>(soldierHerd.GetSoldiers());
        }
        return new List<CombatUnit>();
    }



    public void OnGateActivated(GateActivationPayload payload)
    {
        var soldierPrefab = Resources.Load<GameObject>(currentLevelData.soldierPrefabPath);
        if (soldierPrefab == null) return;

        if (payload.gateInfo is MultiplySoldiersInfo)
        {

            if (payload.soldierDelta > 0)
            {
                foreach (var gateChangeSoldierReaction in gateChangedSoldiersReactions)
                {
                    gateChangeSoldierReaction.OnGateChangedSoldiers(payload.soldierDelta);
                }
                SpawnSoldiers(
                    payload.soldierDelta,
                    soldierPrefab,
                    unit =>
                    {
                        unit.Initialize(GunController.GunType.AK47, null, gunDatabase, null);
                        if (unit is Soldier soldier)
                            soldier.SetGunType(default);
                    }
                );
            }
            else if (payload.soldierDelta < 0)
            {
                foreach (var gateChangeSoldierReaction in gateChangedSoldiersReactions)
                {
                    gateChangeSoldierReaction.OnGateChangedSoldiers(-1);
                }
                payload.touchedSoldier.Die();
            }
        }
        else if ( payload.gateInfo is ChangeGunInfo changeGunInfo)
        {
            ChangeGunInfo info = payload.gateInfo as ChangeGunInfo;
            if (info.requiredHits > 0)
            {
                foreach (var gateChangeSoldierReaction in gateChangedSoldiersReactions)
                {
                    gateChangeSoldierReaction.OnGateChangedSoldiers(-1);
                }
                payload.touchedSoldier?.Die();
            }
        }
    }

    public void SpawnSoldiers(int count, GameObject prefab, Action<CombatUnit> initializer)
    {
        if (currentLevelData == null) return;

        float spacingX = currentLevelData.unitGridSpacing;
        float spacingZ = 0.5f;

        int existing = soldierHerd.SoldierCount;
        int total = existing + count;

        int peak = 1;
        while (DiamondSum(peak) < total) peak++;
        List<int> sequence = BuildDiamond(peak);

        int spawned = 0;
        int index = 0;

        for (int r = 0; r < sequence.Count && index < total; r++)
        {
            int rowWidth = sequence[r];
            float totalWidth = (rowWidth - 1) * spacingX;
            float startX = -totalWidth * 0.5f;

            for (int c = 0; c < rowWidth && index < total; c++)
            {
                float x = startX + c * spacingX;
                float z = r * spacingZ;

                if (index >= existing) // ✅ only spawn new soldiers
                {
                    Vector3 pos = soldierHerd.transform.position + new Vector3(x, 0, -z);
                    GameObject obj = Instantiate(prefab, pos, Quaternion.identity, soldierHerd.transform);

                    CombatUnit unit = obj.GetComponent<CombatUnit>();
                    if (unit != null)
                    {
                        initializer(unit);
                        if (unit is Soldier soldier)
                        {
                            soldierHerd.RegisterSoldier(soldier);
                        }

                        foreach (var reaction in spawnReactions)
                            reaction?.OnUnitSpawn(unit);
                    }
                    spawned++;
                }

                index++;
            }
        }
    }

    private int DiamondSum(int peak)
    {
        int asc = peak * (peak + 1) / 2;
        int desc = (peak - 1) * peak / 2;
        return asc + desc;
    }

    private List<int> BuildDiamond(int peak)
    {
        var seq = new List<int>(peak * 2 - 1);
        for (int w = 1; w <= peak; w++) seq.Add(w);
        for (int w = peak - 1; w >= 1; w--) seq.Add(w);
        return seq;
    }
}
