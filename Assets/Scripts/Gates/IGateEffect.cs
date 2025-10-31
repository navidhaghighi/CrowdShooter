public interface IGateEffect
{
    void Initialize(Gate gate, GateEffectInfo info);
    void OnSoldierTouch(Soldier soldier);
    void OnHeroTouch(Hero hero);
    void OnDamage(int amount);
}
