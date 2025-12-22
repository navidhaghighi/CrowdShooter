public static class GunEffectDispatcher
{
    public static void ApplyEffect(GunData gunData, ITargetable target)
    {
        if (gunData.effectType == GunEffectType.None) return;

        var enemy = target as EnemyController;
        if (enemy == null) return;

        switch (gunData.effectType)
        {
            case GunEffectType.Stun:
                foreach (var herd in EnemyManager.Instance.activeHerds)
                {
                    if (herd.Contains(enemy))
                    {
                        // effectStrength used as stun threshold (damage required)
                        herd.AddEffect(new HerdStunEffect(gunData.effectStrength, gunData.effectDuration));
                        break;
                    }
                }
                break;

            case GunEffectType.Slow:
                foreach (var herd in EnemyManager.Instance.activeHerds)
                {
                    if (herd.Contains(enemy))
                    {
                        herd.AddEffect(new HerdSlowEffect(gunData.effectDuration, gunData.effectStrength));
                        break;
                    }
                }
                break;
        }
    }
}