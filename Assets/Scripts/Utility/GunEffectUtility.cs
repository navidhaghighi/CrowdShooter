using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public static class GunEffectUtility
{
    public static  GunEffectType ParseEffectType(string effectName)
    {
        return effectName.ToLower() switch
        {
            "stun" => GunEffectType.Stun,
            "slow" => GunEffectType.Slow,
            "burn" => GunEffectType.Burn,
            "poison" => GunEffectType.Poison,
            _ => GunEffectType.Stun
        };
    }

    public static string EffectTypeToString(GunEffectType effectType)
    {
        switch (effectType)
        {
            case GunEffectType.None:
                return "None";
            case GunEffectType.Stun:
                return "stun";
            case GunEffectType.Slow:
                return "slow";
            case GunEffectType.Burn:
                return "burn";
            case GunEffectType.Poison:
                return "poison";
            default:
                return "Unknown";
        }
    }

    public static IHerdEffect GetHerdEffectByType(GunEffectType effectType,GunData gunData)
    {
        switch (effectType)
        {
            case GunEffectType.None:
                return null;

            case GunEffectType.Stun:
                return new HerdStunEffect(gunData.effectStrength,gunData.effectDuration);
            case GunEffectType.Slow:
                return new HerdSlowEffect(gunData.effectStrength, gunData.effectDuration);
            case GunEffectType.Burn:
                return null;
            case GunEffectType.Poison:
                return null;

            default:
                return null;
        }
    }

}
