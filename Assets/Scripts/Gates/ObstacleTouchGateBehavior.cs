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

    protected override void HandleInfo(GateEffectInfo info)
    {
    }

    void Update()
    {
        if (!isActive || herd == null || Gate == null) return;

        float halfWidth = Gate.Width * 0.5f;

        // Axis-aligned check around the Gate.Position (XZ only)
        List<Soldier> soldiers = herd.GetAllSoldiers();
        foreach (var soldier in soldiers.ToList())
        {
            Vector3 sPos = soldier.transform.position;
            Vector3 gPos = Gate.Position;

            float dx = sPos.x - gPos.x;
            float dz = sPos.z - gPos.z;

            bool withinX = Mathf.Abs(dx) <= halfWidth;        // respect gate width
            bool withinZ = Mathf.Abs(dz) <= touchDepthZ;      // shallow depth band around gate face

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