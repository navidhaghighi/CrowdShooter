// DefenseCalculator.cs
using UnityEngine;

public static class DefenseCalculator
{
    // Example: returns percent reduction as an integer percent (e.g., 15 means 15%)
    // Tune base and perLevel to your design, or wire to SoldierCostConfig.
    public static int GetDefensePercent(int defenseLevel, float basePercent = 0.05f, float perLevelPercent = 0.01f, float maxPercent = 0.80f)
    {
        float pct = Mathf.Clamp(basePercent + (defenseLevel - 1) * perLevelPercent, 0f, maxPercent);
        return Mathf.RoundToInt(pct * 100f);
    }

    // If you use armor value instead of percent:
    public static int GetArmorValue(int defenseLevel, int baseArmor = 5, int armorPerLevel = 2)
    {
        return baseArmor + (defenseLevel - 1) * armorPerLevel;
    }
}