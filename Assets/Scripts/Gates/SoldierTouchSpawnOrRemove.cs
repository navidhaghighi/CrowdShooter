using UnityEngine;

public class SoldierTouchSpawnOrRemove : GateBehaviorBase, IGateHitUnitReaction
{
    [SerializeField] private HitCounterBehavior counter;   // optional
    private SoldierHerdController herd;

    // For fixed dual-gate values
    private int fixedPositiveSoldiers;
    private int fixedNegativeSoldiers;
    [SerializeField] private bool useFixedValues = false;

    protected override void AfterInitialize()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    public void OnGateHitUnit(CombatUnit unit, int currentHits)
    {
        if (herd == null) return;

        int value = 0;

        if (useFixedValues)
        {
            // Decide based on gate type or inspector setup
            if (fixedPositiveSoldiers > 0)
                value = fixedPositiveSoldiers;
            else if (fixedNegativeSoldiers > 0)
                value = -fixedNegativeSoldiers;
        }
        else if (counter != null)
        {
            value = counter.CurrentCount;
        }

        if (value == 0) return;

        if (value < 0 && unit is Soldier soldier)
        {
            if (useFixedValues)
                Gate.DisableGate();
            soldier.Die();
        }
        else if (value > 0)
        {
            Gate.DisableGate();
            herd.SpawnSoldiers(value);
            enabled = false;
        }
    }

    protected override void HandleInfo(GateEffectInfo info)
    {
        if (info is ExpandingGateInfo expandingInfo)
        {
            fixedPositiveSoldiers = expandingInfo.positiveSoldiers;
            fixedNegativeSoldiers = expandingInfo.negativeSoldiers;
        }
    }
}
