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
            var payload = new GateActivationPayload(shieldInfo, (int)shieldInfo.shieldAmount);

            gate.onGateActivated.Invoke(payload);

            gate.gameObject.SetActive(false);
            return;
        }
    }

    public void OnHeroTouch(Hero hero)
    {
        throw new System.NotImplementedException();
    }

    public void OnSoldierTouch(Soldier soldier)
    {
        gate.gameObject.SetActive(false);
    }
}
