using UnityEngine;

public class GateSFXOnDisable : GateBehaviorBase
{
    public string sfxName = "gate_disable_sfx";
    protected override void HandleInfo(InlineGateEffect info)
    {
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        SoundManager.Instance.PlaySound(sfxName, gate.transform.position);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
}
