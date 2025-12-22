using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ObstacleTouchBehavior : GateBehaviorBase
{
    [SerializeField] private float touchDepthZ = 1.5f; // how far in front/behind gate to count as touching
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private bool deactivateAfterHit = false;

    private SoldierHerdController herd;
    private bool isActive = true;

    protected override void AfterInitialize()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        // no-op
    }

    void Update()
    {
        if (!isActive)
        {
            return;
        }
        if (herd == null)
        {
            return;
        }
        if (Gate == null)
        {
            return;
        }

        float halfWidth = Gate.Width * 0.5f;
        Vector3 gPos = Gate.Position;

        List<Soldier> soldiers = herd.GetAllSoldiers();

        foreach (var soldier in soldiers.ToList())
        {
            if (soldier == null)
            {
                continue;
            }

            Vector3 sPos = soldier.transform.position;
            float dx = sPos.x - gPos.x;
            float dz = sPos.z - gPos.z;

            bool withinX = Mathf.Abs(dx) <= halfWidth;
            bool withinZ = Mathf.Abs(dz) <= touchDepthZ;


            if (withinX && withinZ)
            {
                soldier.TakeDamage(damageAmount);

                if (deactivateAfterHit)
                {
                    isActive = false;
                    enabled = false;
                    return;
                }
            }
        }
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }
}