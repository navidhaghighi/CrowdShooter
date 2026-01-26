using UnityEngine;

public class StackedCylinderGateBehavior : GateBehaviorBase, IGateBehavior,IGateValueReaction
{
    [SerializeField] private GameObject topCylinder;
    [SerializeField] private GameObject middleCylinder;
    [SerializeField] private GameObject bottomCylinder;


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

        topCylinder.SetActive(true);
        middleCylinder.SetActive(true);
        bottomCylinder.SetActive(true);
    }


    public override void OnHit(Gate gate, int damage, Vector3 hitPoint, Vector3 hitNormal)
    {


    }

    public override void OnDisabled(Gate gate)
    {
        // Optional: play VFX or cleanup
        topCylinder.SetActive(false);
        middleCylinder.SetActive(false);
        bottomCylinder.SetActive(false);
    }

    public void OnGateValueChanged(int value)
    {

        float fraction = 1f - (value / (float)totalHealth);

        if (fraction >= 1f / 3f && topCylinder.activeSelf)
        {
            topCylinder.SetActive(false);
        }
        if (fraction >= 2f / 3f && middleCylinder.activeSelf)
        {
            middleCylinder.SetActive(false);
        }
        if (value <= 0 && bottomCylinder.activeSelf)
        {
            bottomCylinder.SetActive(false);
            Gate.DisableGate();
        }
    }
}