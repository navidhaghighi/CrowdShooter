using UnityEngine;

public class HeroShieldEffect : IGateEffect
{
    private Gate gate;
    private HeroShieldGateInfo shieldInfo;
    private int requiredHits;

    public void Initialize(Gate gate, GateEffectInfo info)
    {
        shieldInfo = info as HeroShieldGateInfo;
        requiredHits = shieldInfo.requiredHits;
        gate.SetColor(info.positiveColor);
        gate.SetCounterText(requiredHits.ToString());
    }

    public void OnDamage(int amount)
    {
        requiredHits -= amount;
        if(requiredHits <= 0)
        {
            gate.onGateActivated.Invoke(shieldInfo, shieldInfo.shieldAmount);
            gate.gameObject.SetActive(false);
            return;
        }
    }

    public void OnSoldierTouch(CombatUnit soldier)
    {
        gate.gameObject.SetActive(false);
    }
}
