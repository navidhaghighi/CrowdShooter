using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SoldierUpgradeUI : MonoBehaviour, IBankedSoldiersChangedReaction, IAttackUpgradeReaction, IDefenseUpgradeReaction
{
    [Header("UI Labels")]
    [SerializeField] private TextMeshProUGUI soldierCountCostLabel;
    [SerializeField] private TextMeshProUGUI attackCostLabel;
    [SerializeField] private TextMeshProUGUI defenseCostLabel;

    [Header("Lock Icons")]
    [SerializeField] private GameObject soldierLockIcon;
    [SerializeField] private GameObject attackLockIcon;
    [SerializeField] private GameObject defenseLockIcon;

    [Header("Upgrade Images")]
    [SerializeField] private Image attackImage;
    [SerializeField] private Image defenseImage;
    [SerializeField] private Image sodliersImage;

    [Header("Coin Icons")]
    [SerializeField] private GameObject soldierCoinIcon;
    [SerializeField] private GameObject attackCoinIcon;
    [SerializeField] private GameObject defenseCoinIcon;

    [Header("Config")]
    [SerializeField] private UpgradeLimitConfig limitConfig;
    [SerializeField] private SoldierCostConfig costConfig;

    [SerializeField] private LevelLoader levelLoader;

    // -------------------------
    // Utility
    // -------------------------

    private void SetImageLock(Image image, bool locked)
    {
        if (image == null) return;
        var color = image.color;
        color.a = locked ? 0.6f : 1f;
        image.color = color;
    }

    private void SetCostVisibility(TextMeshProUGUI label, GameObject coinIcon, bool locked)
    {
        if (label != null) label.gameObject.SetActive(!locked);
        if (coinIcon != null) coinIcon.SetActive(!locked);
    }

    // -------------------------
    // Soldiers
    // -------------------------

    public void OnBankedSoldiersChanged(int totalSoldiers)
    {
        if (costConfig == null) return;

        int cost = costConfig.GetSoldierCost(totalSoldiers);
        soldierCountCostLabel.text = $"{cost}";

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = totalSoldiers >= limits.maxSoldiers;
        soldierLockIcon.SetActive(locked);
        SetImageLock(sodliersImage, locked);
        SetCostVisibility(soldierCountCostLabel, soldierCoinIcon, locked);
    }

    public void OnSoldiersInitialized(int initialCount)
    {
        if (costConfig == null) return;

        int cost = costConfig.GetSoldierCost(initialCount);
        soldierCountCostLabel.text = $"{cost}";

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = initialCount >= limits.maxSoldiers;
        soldierLockIcon.SetActive(locked);
        SetImageLock(sodliersImage, locked);
        SetCostVisibility(soldierCountCostLabel, soldierCoinIcon, locked);
    }

    // -------------------------
    // Attack
    // -------------------------

    public void OnAttackInitialized(int level)
    {
        if (costConfig == null) return;

        attackCostLabel.text = $"{costConfig.GetAttackCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxAttack;
        attackLockIcon.SetActive(locked);
        SetImageLock(attackImage, locked);
        SetCostVisibility(attackCostLabel, attackCoinIcon, locked);
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int level)
    {
        if (costConfig == null) return;

        attackCostLabel.text = $"{costConfig.GetAttackCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxAttack;
        attackLockIcon.SetActive(locked);
        SetImageLock(attackImage, locked);
        SetCostVisibility(attackCostLabel, attackCoinIcon, locked);
    }

    // -------------------------
    // Defense
    // -------------------------

    public void OnDefenseInitialized(int level)
    {
        if (costConfig == null) return;

        defenseCostLabel.text = $"{costConfig.GetDefenseCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxDefense;
        defenseLockIcon.SetActive(locked);
        SetImageLock(defenseImage, locked);
        SetCostVisibility(defenseCostLabel, defenseCoinIcon, locked);
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int level)
    {
        if (costConfig == null) return;

        defenseCostLabel.text = $"{costConfig.GetDefenseCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxDefense;
        defenseLockIcon.SetActive(locked);
        SetImageLock(defenseImage, locked);
        SetCostVisibility(defenseCostLabel, defenseCoinIcon, locked);
    }

    public void RefreshLocksForCurrentLevel()
    {
        if (limitConfig == null || levelLoader == null || SoldierBank.Instance == null) return;

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());

        int currentSoldiers = SoldierBank.Instance.TotalSoldiers;
        int attackLevel = SoldierBank.Instance.SoldierAttack;
        int defenseLevel = SoldierBank.Instance.SoldierDefense;

        bool soldierLocked = currentSoldiers >= limits.maxSoldiers;
        bool attackLocked = attackLevel >= limits.maxAttack;
        bool defenseLocked = defenseLevel >= limits.maxDefense;

        soldierLockIcon.SetActive(soldierLocked);
        attackLockIcon.SetActive(attackLocked);
        defenseLockIcon.SetActive(defenseLocked);

        SetImageLock(sodliersImage, soldierLocked);
        SetImageLock(attackImage, attackLocked);
        SetImageLock(defenseImage, defenseLocked);

        SetCostVisibility(soldierCountCostLabel, soldierCoinIcon, soldierLocked);
        SetCostVisibility(attackCostLabel, attackCoinIcon, attackLocked);
        SetCostVisibility(defenseCostLabel, defenseCoinIcon, defenseLocked);
    }
}