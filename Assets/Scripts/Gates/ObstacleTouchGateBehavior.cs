using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ObstacleTouchBehavior : GateBehaviorBase
{
    [SerializeField] private float collisionPaddingX = 0.5f;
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

            float paddedHalfWidth = (Gate.Width * 0.5f) + collisionPaddingX;
            bool withinX = Mathf.Abs(dx) <= paddedHalfWidth;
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Gate.Position, new Vector3(Gate.Width + collisionPaddingX * 2, 1, touchDepthZ * 2));
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }
}