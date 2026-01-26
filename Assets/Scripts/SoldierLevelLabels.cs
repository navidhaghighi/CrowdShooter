using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoldierLevelLabels : MonoBehaviour,
    IAttackUpgradeReaction,
    IDefenseUpgradeReaction,
    IGunChangeReaction,
    IBankedSoldiersChangedReaction,
    IIncomeUpgradeReaction
{
    private int currentSoldiers;
    [SerializeField] private SoldierBank soldierBank;
    [SerializeField] private CoinBank coinBank;

    [Header("Level Labels")]
    [SerializeField] private TextMeshProUGUI attackLevelBadge;
    [SerializeField] private TextMeshProUGUI defenseLevelBadge;
    [SerializeField] private TextMeshProUGUI soldierLevelBadge;
    [SerializeField] private TextMeshProUGUI incomeLevelBadge;

    [Header("Static Labels (on buttons)")]
    [SerializeField] private TextMeshProUGUI attackLevelLabel;
    [SerializeField] private TextMeshProUGUI defenseLevelLabel;
    [SerializeField] private TextMeshProUGUI soldierCountLabel;
    [SerializeField] private TextMeshProUGUI incomeLevelLabel;

    [Header("Total Damage Label")]
    [SerializeField] private TextMeshProUGUI totalDamageLabel;

    [Header("Database Reference")]
    [SerializeField] private GunDatabase gunDatabase;

    // -------------------------
    // Attack
    // -------------------------

    public void OnAttackInitialized(int level)
    {
        if (attackLevelBadge != null)
            attackLevelBadge.text = $"LV {level}";

        UpdateAttackLabel(GunController.Instance.currentGunType, level);
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        UpdateAttackLabel(GunController.Instance.currentGunType, newLevel);

        if (attackLevelBadge != null)
            attackLevelBadge.text = $"LV {newLevel}";
    }

    // -------------------------
    // Defense
    // -------------------------

    public void OnDefenseInitialized(int level)
    {
        defenseLevelLabel.text = $"DEFENSE LV{level}-> LV{level+1}";
        if (defenseLevelBadge != null)
            defenseLevelBadge.text = $"LV {level}";

        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {
        defenseLevelLabel.text = $"DEFENSE {newLevel} → {newLevel+1}";
        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);

        if (defenseLevelBadge != null)
            defenseLevelBadge.text = $"LV {newLevel}";
    }

    // -------------------------
    // Soldiers
    // -------------------------

    public void OnSoldiersInitialized(int initialCount)
    {
        if (soldierLevelBadge != null)
            soldierLevelBadge.text = $"LV {initialCount}";
        soldierCountLabel.text = $"SOLDIERS {initialCount}->{initialCount + 1} ";
        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);
    }

    public void OnBankedSoldiersChanged(int newCount)
    {
        currentSoldiers = newCount;
        UpdateAttackLabel(GunController.Instance.currentGunType,currentSoldiers);
        soldierCountLabel.text = $"SOLDIERS {newCount}->{newCount+1} ";
        if (soldierLevelBadge != null)
            soldierLevelBadge.text = $"LV {newCount}";
    }

    // -------------------------
    // Income
    // -------------------------

    public void OnIncomeInitialized(int level)
    {
        incomeLevelLabel.text = $"INCOME LV{level}-> LV{level+1}";
        if (incomeLevelBadge != null)
            incomeLevelBadge.text = $"LV {level}";
    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        incomeLevelLabel.text = $"INCOME LV{currentLevel}-> LV{currentLevel + 1}";
        if (incomeLevelBadge != null)
            incomeLevelBadge.text = $"LV {currentLevel}";
    }

    // -------------------------
    // Gun
    // -------------------------

    public void OnGunInitialized(GunController.GunType gunType)
    {
        UpdateAttackLabel(gunType, soldierBank.SoldierAttack);
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        UpdateAttackLabel(newGunType, soldierBank.SoldierAttack);
    }

    // -------------------------
    // Helpers
    // -------------------------

    private void UpdateAttackLabel(GunController.GunType gunType, int soldierAttackLevel)
    {
        int current = DamageCalculator.CalculateDamageForAttackLevel(
            gunDatabase,
            gunType,
            soldierAttackLevel
        );
        int next = DamageCalculator.CalculateDamageForAttackLevel(
            gunDatabase,
            gunType,
            soldierAttackLevel + 1
        );
        // Calculate current and next damage values
        int currentDamage = current * soldierBank.TotalSoldiers;
        int nextDamage = next * soldierBank.TotalSoldiers; // assuming you have nextRawDamage defined

        // Assign to attack level label
        attackLevelLabel.text = $"Damage: {currentDamage} → {nextDamage}";


    }

}