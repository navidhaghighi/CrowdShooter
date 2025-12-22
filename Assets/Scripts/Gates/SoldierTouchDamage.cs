using UnityEngine;
using System.Collections.Generic;

public class SoldierTouchDamage : MonoBehaviour, IGateBehavior
{
    [SerializeField] private float touchRange = 1.5f;   // how close soldiers must be
    [SerializeField] private int damageAmount = 1;

    private Gate gate;
    private SoldierHerdController herdController;

    public void OnInitialize(Gate gate, InlineGateEffect info)
    {
        this.gate = gate;
        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    public void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        // This behavior doesn’t care about hits, so ignore
    }

    void Update()
    {
        if (herdController == null || gate == null) return;

        List<Soldier> soldiers = herdController.GetAllSoldiers();
        foreach (var soldier in soldiers)
        {
            float dist = Vector3.Distance(soldier.transform.position, gate.Position);
            if (dist <= touchRange)
            {
                soldier.TakeDamage(damageAmount);
                gate.DisableGate();
            }
        }
    }

    public void OnDisabled(Gate gate)
    {
    }
}
