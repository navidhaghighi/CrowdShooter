public class ChangeGunEffect : IGateEffect
{
    private ChangeGunInfo changeGunInfo;
    private Gate gate;
    private int requiredHits;
    public void Initialize(Gate gate, GateEffectInfo info)
    {
        this.gate = gate;
        this.changeGunInfo = info as ChangeGunInfo;
        requiredHits = changeGunInfo.requiredHits;
        gate.SetCounterText(changeGunInfo.requiredHits.ToString());
        gate.SetColor(info.positiveColor);
    }

    public void OnSoldierTouch(CombatUnit soldier)
    {
        gate.gameObject.SetActive(false);
    }

    public void OnDamage(int amount)
    {
        requiredHits -= amount;
        if (requiredHits <= 0)
        {
            gate.onGateActivated.Invoke(changeGunInfo, (int)changeGunInfo.newGunType);
            gate.gameObject.SetActive(false);
            return;
        }
        gate.SetCounterText(requiredHits.ToString());
    }
}
