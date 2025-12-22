using UnityEngine;
using TMPro; // if you use TextMeshPro

public class SoldierUpgradeUI : MonoBehaviour
{
    [Header("UI Labels")]
    [SerializeField] private TextMeshProUGUI soldierCountCostLabel;
    [SerializeField] private TextMeshProUGUI attackCostLabel;
    [SerializeField] private TextMeshProUGUI defenseCostLabel;

    private void Update()
    {
        if (SoldierBank.Instance == null) return;

        var bank = SoldierBank.Instance;
        var config = bank.GetCostConfig();

        // Show current costs
        soldierCountCostLabel.text = $"{config.GetSoldierCost(bank.TotalSoldiers)}";
        attackCostLabel.text = $"{config.GetAttackCost(bank.SoldierAttack)}";
        defenseCostLabel.text = $"{config.GetDefenseCost(bank.SoldierDefense)}";
    }
}