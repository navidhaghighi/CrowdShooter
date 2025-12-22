using UnityEngine;

public class GateHitSFX : MonoBehaviour,IGateBehavior
{
    [SerializeField] private string sfxName = "gate_hit";

    public void OnDisabled(Gate gate)
    {
    }

    public void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if(enabled)
            SoundManager.Instance.PlaySound(sfxName, gate.Position);
    }

    public void OnInitialize(Gate gate, InlineGateEffect info)
    {
    }
}
