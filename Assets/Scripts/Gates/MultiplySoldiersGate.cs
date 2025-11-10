using System;
using UnityEngine;

public class MultiplySoldiersGate : Gate
{
    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, Action<GateActivationPayload> onGateDestroyed, GateMover mover)
    {
        base.Initialize(info, gunDatabase, onGateDestroyed, mover);
        if (info is MultiplySoldiersInfo multiplyInfo)
        {
            this.gateInfo = multiplyInfo;
            hitCounterText.text =  multiplyInfo.soldiersCount.ToString();
            requiredHits = multiplyInfo.soldiersCount;
        }
        else
        {
            Debug.LogError("Invalid GateEffectInfo type for MultiplySoldiersGate");
        }   
    }

    protected override void OnHeroTouch(Hero hero)
    {
        base.OnHeroTouch(hero);
        GateActivationPayload payload = new GateActivationPayload(gateInfo, requiredHits);
        payload.touchedHero = hero;
        onGateActivated.Invoke(payload);
    }

    protected override void OnSoldierTouch(Soldier soldier)
    {
        base.OnSoldierTouch(soldier);
        GateActivationPayload payload = new GateActivationPayload(gateInfo, requiredHits);
        payload.touchedSoldier = soldier;
        onGateActivated.Invoke(payload);
    }

    protected override void OnDamage(int damage)
    {
        requiredHits+= damage;
        base.OnDamage(damage);
    }
}
