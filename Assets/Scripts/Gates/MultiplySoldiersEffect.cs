public class MultiplySoldiersEffect : IGateEffect
{
    private MultiplySoldiersInfo gateInfo;
    private Gate gate;

    private int soldiersToAdd = 0;
    public void Initialize(Gate gate, GateEffectInfo info)
    {
        this.gate = gate ;
        this.gateInfo = info as MultiplySoldiersInfo;
        gate.SetCounterText(gateInfo.soldiersCount.ToString());
        soldiersToAdd = gateInfo.soldiersCount;
        gate.SetColor(soldiersToAdd > 0 ? info.positiveColor : info.negativeColor);
    }

    public void OnSoldierTouch(Soldier soldier)
    {
        var payload = new GateActivationPayload(gateInfo, soldiersToAdd)
        {
            touchedSoldier = soldier
        };

        gate.onGateActivated.Invoke(payload);
        gate.gameObject.SetActive(false);
    }


    public void OnDamage(int amount)
    {
        soldiersToAdd += amount;
        gate.SetColor(soldiersToAdd > 0 ? gateInfo.positiveColor : gateInfo.negativeColor);
        gate.SetCounterText(soldiersToAdd.ToString());
    }

    public void OnHeroTouch(Hero hero)
    {
        var payload = new GateActivationPayload(gateInfo, soldiersToAdd)
        {
            touchedHero = hero
        };

        gate.onGateActivated.Invoke(payload);
        gate.gameObject.SetActive(false);
    }

}
