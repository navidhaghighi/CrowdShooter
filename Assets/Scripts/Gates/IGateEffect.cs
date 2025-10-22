public interface IGateEffect
{
    void Initialize(Gate gate, GateEffectInfo info);
    void OnSoldierTouch(CombatUnit soldier);
    void OnDamage(int amount);
}
