using UnityEngine;
using System.Collections.Generic;

public class FinaleBarrierSpawner : MonoBehaviour, IGameplayStep
{
    [SerializeField] private GameObject barrierPrefab;
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;
    [SerializeField] private Vector3 spawnRotationEuler = Vector3.zero;

    [SerializeField] private WaveData finaleWaves; // assign a separate WaveData asset for finale

    private Transform startPoint;
    private Transform endPoint;
    private GameObject barrierParent;


    public bool IsFinished {get;set;}
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        startPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.finaleStartPoint);
        endPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.finaleEndPoint);

        Reset();
        SpawnFinaleTimeline();
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        if (barrierParent != null)
        {
            Destroy(barrierParent);
            LevelContext.Instance.UnregisterObject(ContextObjectKeys.finaleBarrierParent);
        }

        IsFinished = false;
        IsSuccessful = false;
    }

    private void SpawnFinaleTimeline()
    {
        if (finaleWaves == null || finaleWaves.timeline == null)
        {
            Debug.LogError("FinaleBarrierSpawner: No finale WaveData assigned!");
            IsSuccessful = false;
            return;
        }

        barrierParent = new GameObject("FinaleBarriers");
        LevelContext.Instance.RegisterObject(ContextObjectKeys.finaleBarrierParent, barrierParent.transform);

        Quaternion spawnRotation = Quaternion.Euler(spawnRotationEuler);

        foreach (var entry in finaleWaves.timeline)
        {
            switch (entry.type)
            {
                case SpawnTimelineEntry.EntryType.EnemyGroup:
                    {
                        var herd = GetComponent<EnemyHerdController>();
                        if (herd != null && entry.inlineEnemies.Count > 0)
                            herd.SpawnDiamondFormation(entry.inlineEnemies[0]); // or loop through inlineEnemies
                        break;
                    }

                case SpawnTimelineEntry.EntryType.GateGroup:
                    {
                        foreach (var gateInfo in entry.inlineGates)
                        {
                            // Resolve an obstacles info inside the provided gateInfo (supports composite)
                            var obstacles = ResolveObstaclesInfo(gateInfo);
                            if (obstacles == null) continue;

                            int rows = obstacles.rows;
                            int columns = obstacles.columns;
                            float columnSpacing = obstacles.columnSpacing;

                            Vector3 totalDistance = endPoint.position - startPoint.position;
                            Vector3 rowStep = totalDistance / Mathf.Max(rows, 1);
                            Vector3 direction = totalDistance.normalized;
                            Vector3 perpendicular = Vector3.Cross(direction, Vector3.up).normalized;

                            for (int r = 0; r < rows; r++)
                            {
                                Vector3 rowBase = startPoint.position + rowStep * r;
                                int rowHits = Mathf.RoundToInt(obstacles.baseRequiredHits * Mathf.Pow(obstacles.rowMultiplier, r));

                                for (int c = 0; c < columns; c++)
                                {
                                    Vector3 spawnPos = rowBase
                 + perpendicular * (c * columnSpacing)
                 + spawnOffset
                 + new Vector3(obstacles.xOffset, 0f, obstacles.zOffset);
                                    GameObject gateObj = Instantiate(barrierPrefab, spawnPos, spawnRotation, barrierParent.transform);
                                    gateObj.name = $"FinaleBarrier_R{r}_C{c}";
                                    Gate gate = gateObj.GetComponent<Gate>();

                                    InlineGateEffect clonedGateInfo = CloneGateInfo(gateInfo);

                                    // Override baseRequiredHits for this row
                                    OverrideRequiredHits(clonedGateInfo, rowHits);

                                    // Assign row/column metadata if it's an obstacle
                                    if (clonedGateInfo is InlineObstaclesGate o)
                                    {
                                        o.rowIndex = r;
                                        o.columnIndex = c;
                                    }
                                    else if(clonedGateInfo is InlineCompositeGate comp)
                                    {
                                        foreach (var item in comp.subEffects)
                                        {
                                            if(item is InlineObstaclesGate)
                                            {
                                                (item as InlineObstaclesGate).rowIndex = r;
                                                (item as InlineObstaclesGate).columnIndex = c;
                                            }
                                        }
                                    }

                                    gate.Initialize(clonedGateInfo);
                                }
                            }
                        }
                        break;
                    }

                case SpawnTimelineEntry.EntryType.Spacer:
                    // optional spacer handling
                    break;
            }
        }
    }

    private InlineObstaclesGate ResolveObstaclesInfo(InlineGateEffect info)
    {
        if (info is InlineObstaclesGate single)
            return single;

        if (info is InlineCompositeGate composite)
        {
            foreach (var subInfo in composite.subEffects)
            {
                if (subInfo is InlineObstaclesGate obstacles)
                    return obstacles;
            }
        }

        return null;
    }

    // --- Deep clone helpers ---

    private InlineGateEffect CloneGateInfo(InlineGateEffect info)
    {
        if (info == null)
        {
            Debug.LogWarning("CloneGateInfo: input info is null");
            return null;
        }

        // InlineObstaclesGate
        if (info is InlineObstaclesGate o)
        {
            return new InlineObstaclesGate
            {
                rows = o.rows,
                columns = o.columns,
                columnSpacing = o.columnSpacing,
                baseRequiredHits = o.baseRequiredHits,
                rowMultiplier = o.rowMultiplier
            };
        }

        // InlineCompositeGate
        if (info is InlineCompositeGate comp)
        {
            var clone = new InlineCompositeGate
            {
                // Capacity set for efficiency, Count remains 0 until Add
                subEffects = new List<InlineGateEffect>(comp.subEffects != null ? comp.subEffects.Count : 0)
            };

            if (comp.subEffects == null)
            {
                Debug.LogWarning("CloneGateInfo: composite.subEffects is null");
                return clone;
            }

            for (int i = 0; i < comp.subEffects.Count; i++)
            {
                var sub = comp.subEffects[i];
                var subClone = CloneGateInfo(sub);

                // Add even if null to preserve shape and highlight data issues
                clone.subEffects.Add(subClone);

                if (sub == null)
                    Debug.LogWarning($"CloneGateInfo: original composite subEffects[{i}] is null");
                if (subClone == null)
                    Debug.LogWarning($"CloneGateInfo: cloned composite subEffects[{i}] is null (type {sub?.GetType().Name})");
            }

            return clone;
        }

        // GateCoinRewardGate
        if (info is GateCoinRewardGate reward)
        {
            return new GateCoinRewardGate
            {
                coinRewardPerHit = reward.coinRewardPerHit
            };
        }

        // TODO: handle other InlineGateEffect subtypes here as you add them
        Debug.LogWarning($"CloneGateInfo: Unhandled gate effect type {info.GetType().Name}, returning null");
        return null;
    }
    private void OverrideRequiredHits(InlineGateEffect info, int rowHits)
    {
        if (info is InlineObstaclesGate o)
        {
            o.baseRequiredHits = rowHits;
        }
        else if (info is InlineCompositeGate comp)
        {
            foreach (var sub in comp.subEffects)
                OverrideRequiredHits(sub, rowHits);
        }
    }
}