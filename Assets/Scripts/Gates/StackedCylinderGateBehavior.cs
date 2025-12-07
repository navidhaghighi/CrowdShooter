using UnityEngine;

public class StackedCylinderGateBehavior : GateBehaviorBase, IGateBehavior
{
    [SerializeField] private GameObject topCylinder;
    [SerializeField] private GameObject middleCylinder;
    [SerializeField] private GameObject bottomCylinder;

    private Gate gate;
    [SerializeField]
    private HitCounterBehavior hitCounter;

    private int totalHealth;

    protected override void HandleInfo(GateEffectInfo info)
    {
        if (info is HitCounterInfo hitInfo)
        {
            totalHealth = hitInfo.startHits;
        }
        else if (info is ObstaclesGateInfo obstacleInfo)
        {
            totalHealth = obstacleInfo.requiredHits; // ✅ handle dynamic obstacle info
        }

        this.gate = gate;
        topCylinder.SetActive(true);
        middleCylinder.SetActive(true);
        bottomCylinder.SetActive(true);
    }


    public override void OnHit(Gate gate, int damage, Vector3 hitPoint, Vector3 hitNormal)
    {

        float fraction = 1f - (hitCounter.CurrentCount / (float)totalHealth);

        if (fraction >= 1f / 3f && topCylinder.activeSelf)
        {
            topCylinder.SetActive(false);
        }
        if (fraction >= 2f / 3f && middleCylinder.activeSelf)
        {
            middleCylinder.SetActive(false);
        }
        if (hitCounter.CurrentCount <= 0 && bottomCylinder.activeSelf)
        {
            bottomCylinder.SetActive(false);
            gate.DisableGate();
        }

    }

    public override void OnDisabled(Gate gate)
    {
        // Optional: play VFX or cleanup
    }
}