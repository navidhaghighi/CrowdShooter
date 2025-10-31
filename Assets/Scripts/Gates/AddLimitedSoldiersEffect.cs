using UnityEngine;

public class AddLimitedSoldiersEffect : IGateEffect
{
    private AddLimitedSoldiersInfo gateInfo;
    private AddLimitedSoldierGate addSoldiersGate;
    private int requiredHits;
    public void Initialize(Gate gate, GateEffectInfo info)
     {
        this.addSoldiersGate = gate as AddLimitedSoldierGate;
        this.gateInfo = info as AddLimitedSoldiersInfo;
        requiredHits = gateInfo.shotsRequired;
        gate.SetCounterText(requiredHits.ToString());
        gate.SetColor(info.positiveColor);
    }

    public void OnDamage(int amount)
    {
        requiredHits -= amount;
        if(requiredHits <= 0)
        {
            var payload = new GateActivationPayload(gateInfo, gateInfo.rewardCount);

            addSoldiersGate.onGateActivated.Invoke(payload);
            addSoldiersGate.gameObject.SetActive(false);
            return;
        }
        addSoldiersGate.SetCounterText(requiredHits.ToString());
    }

    public void OnHeroTouch(Hero hero)
    {
        // Do nothing for now
    }

    public void OnSoldierTouch(Soldier soldier)
    {
     //   addSoldiersGate.onGateActivated.Invoke(gateInfo, gateInfo.rewardCount);
        addSoldiersGate.gameObject.SetActive(false);
    }

}
