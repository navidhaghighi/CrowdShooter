using UnityEngine;

public class ParticleOnGateDisable : GateBehaviorBase
{
    [SerializeField]
    private ParticleSystem particle;
    [SerializeField]
    private Transform spawnTransform;
    protected override void HandleInfo(InlineGateEffect info)
    {
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        //detach the particle so the particle will be played even if the gameobject itself turns off(gate gameobject)
        particle.transform.position = spawnTransform.position;
        particle.transform.SetParent(null);
        particle.gameObject.SetActive(true);

        particle.Play();
    }
}
