using System;
using UnityEngine;

public class MultiplySoldiersGate : Gate
{
    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, GateMover mover)
    {
        base.Initialize(info, gunDatabase, mover);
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
        GateManager.Instance.OnGateActivated(payload);
        DestroyGate();
    }

    protected override void OnSoldierTouch(Soldier soldier)
    {
        //each time hitting a soldier increase required hits , this way i will give a bit of small chance that soldier might still get extra soldiers and also making sure the gate can't do infinite damage and kill inifinite soldiers (only kill limited amount of soldiers)
        requiredHits += 1;
        base.OnSoldierTouch(soldier);
        GateActivationPayload payload = new GateActivationPayload(gateInfo, requiredHits);
        payload.touchedSoldier = soldier;
        GateManager.Instance.OnGateActivated(payload);
        if(requiredHits>0)//only destroy the gate if the gate's number is positive to give soldier one last chance to shoot it and make it positive and also letting the gate ram through soldiers destroying more and more
            DestroyGate();

    }

    public override void DestroyGate()
    {
        base.DestroyGate();
        gameObject.SetActive(false);
    }

    protected override void OnDamage(int damage)
    {
        requiredHits+= damage;
        base.OnDamage(damage);
    }
}
