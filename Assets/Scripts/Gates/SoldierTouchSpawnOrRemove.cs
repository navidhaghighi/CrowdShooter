using UnityEngine;

public class SoldierTouchSpawnOrRemove : GateBehaviorBase, IGateHitUnitReaction, IGateMaxReachedReaction
{
    [SerializeField] private HitCounterBehavior counter;   // required for dynamic values
    private SoldierHerdController herd;
    //using fixed values means delete exactly X number of soldiers or spawn exactly X number of soldiers
    [SerializeField]
    private bool useFixedValues = false;

    protected override void AfterInitialize()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    public void OnGateHitUnit(CombatUnit unit, int currentHits)
    {
        Debug.Log($"[Gate] hit object {this.gameObject}");
        if (herd == null || !enabled) return;

        if (counter == null) return;

        int value = counter.CurrentCount;
        if (value == 0) return;

        if (value > 0)
        {
            // Spawn soldiers
            herd.SpawnSoldiers(value);
            Gate.DisableGate();
            enabled = false;
            Debug.Log($"[Gate] Spawned {value} soldiers.");
        }
        else if (value < 0)
        {
            // Remove soldiers
            int removeCount = Mathf.Abs(value);
            if (useFixedValues)
            {
                herd.RemoveBatchSoldiers(removeCount);   // <-- implement this in SoldierHerdController
                Gate.DisableGate();
                enabled = false;

            }
            else unit.Die();
            Debug.Log($"[Gate] Removed {removeCount} soldiers.");
        }
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        // No fixed values anymore — everything comes from counter
    }

    public void OnGateMaxReached(int maxValue)
    {
        OnGateHitUnit(null, maxValue);
    }
}