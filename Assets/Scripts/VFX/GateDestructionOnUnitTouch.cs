using UnityEngine;

public class GateDestructionOnUnitTouch : MonoBehaviour,IGateHitUnitReaction
{
    public void OnGateHitUnit(CombatUnit unit,int currentHits)
    {
        if(currentHits<0)
        FXManager.Instance.SpawnFX("red_debris", unit.transform.position);
        else
            FXManager.Instance.SpawnFX("blue_debris", unit.transform.position);

    }
}
