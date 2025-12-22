using UnityEngine;
using static GunController;


public class GunChangeBehavior : GateBehaviorBase
{
    private GunController.GunType newGunType;
    [SerializeField]
    private HitCounterBehavior counter;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is ChangeGunGateEffect gunInfo)
        {
            newGunType = gunInfo.newGunType;
        }
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if(enabled == false) return;
        if (counter.CurrentCount <= 0)
        {
            var gunController = LevelContext.Instance.GetObject<GunController>(ContextObjectKeys.gunControllerKey);
            gunController?.ChangeGun(newGunType);
            gate.DisableGate();
        }
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }

}
