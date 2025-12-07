using UnityEngine;

[CreateAssetMenu(menuName = "GateEffects/HitCounter")]
public class HitCounterInfo : GateEffectInfo
{
    public int startHits = 10; // can be positive or negative
    public bool destroyOnComplete = true;
}