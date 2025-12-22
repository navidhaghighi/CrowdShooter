// DamageCalculator.cs
using UnityEngine;

public static class DamageCalculator
{
    // Existing: uses SoldierBank internally
    public static int CalculateDamage(GunDatabase gunDatabase, GunController.GunType gunType, float damageMultiplier = 1f)
    {
        if (gunDatabase == null) return 0;
        var gunData = gunDatabase.GetGun(gunType);
        if (gunData == null) return 0;

        int soldierAttack = LevelContext.Instance
            .GetObject<SoldierBank>(ContextObjectKeys.soldierBankKey).SoldierAttack;

        float baseEffective = gunData.damage * gunData.rarityMultiplier + gunData.damageBonus;
        return Mathf.RoundToInt(baseEffective * soldierAttack * damageMultiplier);
    }

    // New: explicit attack level input (no global state)
    public static int CalculateDamageForAttackLevel(GunDatabase gunDatabase, GunController.GunType gunType, int soldierAttack, float damageMultiplier = 1f)
    {
        if (gunDatabase == null) return 0;
        var gunData = gunDatabase.GetGun(gunType);
        if (gunData == null) return 0;

        float baseEffective = gunData.damage * gunData.rarityMultiplier + gunData.damageBonus;
        return Mathf.RoundToInt(baseEffective * soldierAttack * damageMultiplier);
    }
}