using UnityEngine;

public class GateHitUnitSFX : MonoBehaviour,IGateHitUnitReaction
{
    public string sfxName = "gate_activate";
    public void OnGateHitUnit(CombatUnit unit)
    {
        SoundManager.Instance.PlaySound(sfxName, transform.position);
    }


}
