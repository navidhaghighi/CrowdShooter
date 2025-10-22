public static class GateEffectFactory
{
    public static IGateEffect CreateHandler(GateEffectInfo info)
    {
        if (info is MultiplySoldiersInfo) return new MultiplySoldiersEffect();
        if (info is ChangeGunInfo) return new ChangeGunEffect();
        if (info is AddLimitedSoldiersInfo) return new AddLimitedSoldiersEffect();
        if (info is HeroShieldGateInfo) return new HeroShieldEffect();
        //if (info is ArmorInfo) return new ArmorEffect();
       // if (info is HealthRecoveryInfo) return new HealthRecoveryEffect();

        throw new System.NotImplementedException($"No handler for type {info.GetType().Name}");
    }
}
