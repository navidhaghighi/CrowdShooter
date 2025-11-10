using System;
using UnityEngine;

public class GunChangeGate : Gate
{
    private GunController.GunType newGunType;
    public override float Width => 3;
    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, Action<GateActivationPayload> onGateDestroyed, GateMover mover)
    {
        base.Initialize(info, gunDatabase, onGateDestroyed, mover);
        ChangeGunInfo gunChangeInfo = info as ChangeGunInfo;
        newGunType = gunChangeInfo.newGunType;
        requiredHits = gunChangeInfo.requiredHits;
    }

    protected override void OnDamage(int damage)
    {
        requiredHits -= damage;
        base.OnDamage(damage);
        if(requiredHits<=0)
        {
            GateActivationPayload payload = new GateActivationPayload(gateInfo,0);  
            payload.newGunType =  newGunType;
            onGateActivated.Invoke(payload);
            DestroyGate();
        }
    }
 
}
