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

    public void OnSoldierTouch(CombatUnit soldier)
    {
        gate.onGateActivated.Invoke(gateInfo, soldiersToAdd);
        gate.gameObject.SetActive(false);
    }

    public void OnDamage(int amount)
    {
        soldiersToAdd += amount;
        gate.SetCounterText(soldiersToAdd.ToString());
    }
}
