using UnityEngine;

[CreateAssetMenu(menuName = "Game/SoldierCostConfig")]
public class SoldierCostConfig : ScriptableObject
{
    [Header("Soldier Count Upgrade")]
    public int soldierBaseCost = 50;
    public float soldierExponentialFactor = 1.2f;
    public int soldierLinearIncrement = 10;

    [Header("Attack Upgrade")]
    public int attackBaseCost = 100;
    public float attackExponentialFactor = 1.3f;
    public int attackLinearIncrement = 20;

    [Header("Defense Upgrade")]
    public int defenseBaseCost = 80;
    public float defenseExponentialFactor = 1.25f;
    public int defenseLinearIncrement = 15;

    [Header("Income Upgrade")]
    public int incomeBaseCost = 200;
    public float incomeExponentialFactor = 1.35f;
    public int incomeLinearIncrement = 25;

    public int GetSoldierCost(int currentCount)
    {
        float cost = soldierBaseCost * Mathf.Pow(soldierExponentialFactor, currentCount) +
                     (soldierLinearIncrement * currentCount);
        return Mathf.RoundToInt(cost);
    }

    public int GetAttackCost(int currentLevel)
    {
        float cost = attackBaseCost * Mathf.Pow(attackExponentialFactor, currentLevel) +
                     (attackLinearIncrement * currentLevel);
        return Mathf.RoundToInt(cost);
    }

    public int GetDefenseCost(int currentLevel)
    {
        float cost = defenseBaseCost * Mathf.Pow(defenseExponentialFactor, currentLevel) +
                     (defenseLinearIncrement * currentLevel);
        return Mathf.RoundToInt(cost);
    }

    public int GetIncomeCost(int currentLevel)
    {
        float cost = incomeBaseCost * Mathf.Pow(incomeExponentialFactor, currentLevel) +
                     (incomeLinearIncrement * currentLevel);
        return Mathf.RoundToInt(cost);
    }
}