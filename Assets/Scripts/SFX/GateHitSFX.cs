using UnityEngine;

public class GateHitSFX : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private string sfxName = "gate_hit";

    public void OnGateHit(Gate gate)
    {
        SoundManager.Instance.QueueSFX(sfxName, gate.Position);
    }
}
