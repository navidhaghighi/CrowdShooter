using UnityEngine;

public class GateDestructionOnUnitTouch : MonoBehaviour,IGateHitUnitReaction
{
    public void OnGateHitUnit(CombatUnit unit)
    {
       FXManager.Instance.SpawnFX("blue_debris", unit.transform.position);

    }
}
