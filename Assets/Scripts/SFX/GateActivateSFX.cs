using UnityEngine;

public class GateActivateSFX : MonoBehaviour, IGateHitUnitReaction
{
    public void OnGateHitUnit(CombatUnit unit, int currentHits)
    {
        SoundManager.Instance.PlaySound("gate_activate",transform.position);
    }
}
