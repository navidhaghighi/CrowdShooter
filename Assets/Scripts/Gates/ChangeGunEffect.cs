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

    public void OnSoldierTouch(Soldier soldier)
    {
        gate.gameObject.SetActive(false);
    }

    public void OnDamage(int amount)
    {
        requiredHits -= amount;
        if (requiredHits <= 0)
        {
            var payload = new GateActivationPayload(changeGunInfo, (int)changeGunInfo.newGunType);
            payload.newGunType = changeGunInfo.newGunType;
            gate.onGateActivated.Invoke(payload);
            gate.gameObject.SetActive(false);
            return;
        }
        gate.SetCounterText(requiredHits.ToString());
    }

    public void OnHeroTouch(Hero hero)
    {
        throw new System.NotImplementedException();
    }
}
