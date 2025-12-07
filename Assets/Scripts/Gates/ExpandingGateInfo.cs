using UnityEngine;

[CreateAssetMenu(menuName = "GateEffects/ExpandingGate")]
public class ExpandingGateInfo : GateEffectInfo
{
    public int shieldAmount;
    public int requiredHits;
    public int positiveSoldiers;
    public int negativeSoldiers;

    [Tooltip("Multiplier applied to each growth step. Smaller values slow growth.")]
    public float growthFactor = 0.1f;
}
