using RTLTMPro;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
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
    [SerializeField] private RTLTextMeshPro attackLevelBadge;
    [SerializeField] private RTLTextMeshPro defenseLevelBadge;
    [SerializeField] private RTLTextMeshPro soldierLevelBadge;
    [SerializeField] private RTLTextMeshPro incomeLevelBadge;

    [Header("Static Labels (on buttons)")]
    [SerializeField] private RTLTextMeshPro attackLevelLabel;
    [SerializeField] private RTLTextMeshPro defenseLevelLabel;
    [SerializeField] private RTLTextMeshPro soldierCountLabel;
    [SerializeField] private RTLTextMeshPro incomeLevelLabel;

    [Header("Total Damage Label")]
    [SerializeField] private RTLTextMeshPro totalDamageLabel;

    [Header("Database Reference")]
    [SerializeField] private GunDatabase gunDatabase;

    // -------------------------
    // Attack
    // -------------------------

    public void OnAttackInitialized(int level)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        if (attackLevelBadge != null)
            attackLevelBadge.text = $"{localizedString.GetLocalizedString()} {level}";

        UpdateAttackLabel(GunController.Instance.currentGunType, level);
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");
        UpdateAttackLabel(GunController.Instance.currentGunType, newLevel);

        if (attackLevelBadge != null)
            attackLevelBadge.text = $"{localizedString.GetLocalizedString()} {newLevel}";
    }

    // -------------------------
    // Defense
    // -------------------------

    public void OnDefenseInitialized(int level)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        defenseLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{level}";
        if (defenseLevelBadge != null)
            defenseLevelBadge.text = $"{localizedString.GetLocalizedString()}  {level}";

        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        defenseLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{newLevel}";
        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);

        if (defenseLevelBadge != null)
            defenseLevelBadge.text = $"{localizedString.GetLocalizedString()}  {newLevel}";
    }

    // -------------------------
    // Soldiers
    // -------------------------

    public void OnSoldiersInitialized(int initialCount)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        if (soldierLevelBadge != null)
            soldierLevelBadge.text = $"{localizedString.GetLocalizedString()}  {initialCount}";
        soldierCountLabel.text = $"{localizedString.GetLocalizedString()}\n{initialCount}";
        UpdateAttackLabel(GunController.Instance.currentGunType, soldierBank.SoldierAttack);
    }

    public void OnBankedSoldiersChanged(int newCount)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        currentSoldiers = newCount;
        UpdateAttackLabel(GunController.Instance.currentGunType,currentSoldiers);
        soldierCountLabel.text = $"{localizedString.GetLocalizedString()}\n{newCount}";
        if (soldierLevelBadge != null)
            soldierLevelBadge.text = $"{localizedString.GetLocalizedString()}   {newCount}";
    }

    // -------------------------
    // Income
    // -------------------------

    public void OnIncomeInitialized(int level)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        incomeLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{level}";
        if (incomeLevelBadge != null)
            incomeLevelBadge.text = $"{localizedString.GetLocalizedString()} {level}";
    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        incomeLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{currentLevel}";
        if (incomeLevelBadge != null)
            incomeLevelBadge.text = $"{localizedString.GetLocalizedString()} {currentLevel}";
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
        var localizedString = new LocalizedString("UI_Txt", "level");
        // Assign to attack level label
        attackLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{soldierAttackLevel}";


    }

}