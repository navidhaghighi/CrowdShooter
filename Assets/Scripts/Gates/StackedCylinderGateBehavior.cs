using UnityEngine;

public class StackedCylinderGateBehavior : GateBehaviorBase, IGateBehavior
{
    [SerializeField] private GameObject topCylinder;
    [SerializeField] private GameObject middleCylinder;
    [SerializeField] private GameObject bottomCylinder;

    private Gate gate;
    [SerializeField]
    private HitCounterBehavior hitCounter;

    [SerializeField] private MonoBehaviour[] hitReactionSources;
    private IHitReaction[] hitReactions;
    private int totalHealth;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is InlineHitCounterGate hitInfo)
        {
            totalHealth = hitInfo.startHits;
        }
        else if (info is InlineObstaclesGate obstacleInfo)
        {
            totalHealth = obstacleInfo.baseRequiredHits; // ✅ handle dynamic obstacle info
        }
        hitReactions = System.Array.ConvertAll(hitReactionSources, x => x as IHitReaction);

        this.gate = gate;
        topCylinder.SetActive(true);
        middleCylinder.SetActive(true);
        bottomCylinder.SetActive(true);
    }


    public override void OnHit(Gate gate, int damage, Vector3 hitPoint, Vector3 hitNormal)
    {
        foreach (var hitReaction in hitReactions)
        {
            hitReaction.OnHit(damage,gate.gameObject);
        }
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