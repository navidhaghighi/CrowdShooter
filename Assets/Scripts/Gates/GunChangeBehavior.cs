using UnityEngine;
using static GunController;


public class GunChangeBehavior : GateBehaviorBase,IGateValueReaction
{
    private GunController.GunType newGunType;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is ChangeGunGateEffect gunInfo)
        {
            newGunType = gunInfo.newGunType;
        }
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }

    public void OnGateValueChanged(int value)
    {
        if (value <= 0&&enabled)
        {
            var gunController = LevelContext.Instance.GetObject<GunController>(ContextObjectKeys.gunControllerKey);
            gunController?.ChangeGun(newGunType);
            Gate.DisableGate();
        }
    }
}
