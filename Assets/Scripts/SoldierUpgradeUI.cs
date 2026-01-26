using UnityEngine;
using TMPro;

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

    [Header("Config")]
    [SerializeField] private UpgradeLimitConfig limitConfig;
    [SerializeField] private SoldierCostConfig costConfig;

    [SerializeField] private LevelLoader levelLoader;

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
    }

    public void OnSoldiersInitialized(int initialCount)
    {
        if (costConfig == null) return;

        int cost = costConfig.GetSoldierCost(initialCount);
        soldierCountCostLabel.text = $"{cost}";

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = initialCount >= limits.maxSoldiers;
        soldierLockIcon.SetActive(locked);
        // No "you upgraded" message here
    }

    // -------------------------
    // Attack
    // -------------------------

    public void OnAttackInitialized(int level)
    {
        if (costConfig == null) return;

        attackCostLabel.text = $"{costConfig.GetAttackCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        attackLockIcon.SetActive(level >= limits.maxAttack);
        // No "You upgraded!" message here
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int level)
    {
        if (costConfig == null) return;

        attackCostLabel.text = $"{costConfig.GetAttackCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        attackLockIcon.SetActive(level >= limits.maxAttack);

        // Here you could show feedback like "You upgraded your attack to level X"
    }

    // -------------------------
    // Defense
    // -------------------------

    public void OnDefenseInitialized(int level)
    {
        if (costConfig == null) return;

        defenseCostLabel.text = $"{costConfig.GetDefenseCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        defenseLockIcon.SetActive(level >= limits.maxDefense);
        // No "You upgraded!" message here
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int level)
    {
        if (costConfig == null) return;

        defenseCostLabel.text = $"{costConfig.GetDefenseCost(level)}";
        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxDefense;
        defenseLockIcon.SetActive(locked);

        // Here you could show feedback like "You upgraded your defense to level X"
    }

    public void RefreshLocksForCurrentLevel()
    {
        if (limitConfig == null || levelLoader == null || SoldierBank.Instance == null) return;

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());

        // Pull values directly from SoldierBank singleton
        int currentSoldiers = SoldierBank.Instance.TotalSoldiers;
        int attackLevel = SoldierBank.Instance.SoldierAttack;
        int defenseLevel = SoldierBank.Instance.SoldierDefense;

        // Soldiers
        soldierLockIcon.SetActive(currentSoldiers >= limits.maxSoldiers);

        // Attack
        attackLockIcon.SetActive(attackLevel >= limits.maxAttack);

        // Defense
        defenseLockIcon.SetActive(defenseLevel >= limits.maxDefense);
    }



}