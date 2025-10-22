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
            addSoldiersGate.onGateActivated.Invoke(gateInfo, gateInfo.rewardCount);
            addSoldiersGate.gameObject.SetActive(false);
            return;
        }
        addSoldiersGate.SetCounterText(requiredHits.ToString());
    }

    public void OnSoldierTouch(CombatUnit soldier)
    {
        addSoldiersGate.onGateActivated.Invoke(gateInfo, gateInfo.rewardCount);
        addSoldiersGate.gameObject.SetActive(false);
    }

}
