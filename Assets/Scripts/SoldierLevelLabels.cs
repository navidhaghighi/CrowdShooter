using UnityEngine;
using TMPro;

public class SoldierLevelLabels : MonoBehaviour, IAttackUpgradeReaction, IDefenseUpgradeReaction, IGunChangeReaction
{
    [SerializeField]
    private SoldierBank bank;

    [Header("Static Labels (on buttons)")]
    [SerializeField] private TextMeshProUGUI attackLevelLabel;
    [SerializeField] private TextMeshProUGUI defenseLevelLabel;

    [Header("Animated Feedback Prefab")]
    [SerializeField] private TextMeshProUGUI feedbackPrefab; // assign a TMP prefab with background
    [SerializeField] private Transform feedbackParent;       // optional, where to spawn (e.g. canvas)

    [SerializeField] private float feedbackDuration = 1.0f;
    [SerializeField] private Color feedbackFlashColor = Color.yellow;

    [Header("Database Reference")]
    [SerializeField] private GunDatabase gunDatabase;

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        ShowUpgradeFeedback($"Attack upgraded to Level {newLevel}! Damage: {oldValue} → {newValue}");
        UpdateAttackLabel(GunController.Instance.currentGun, newLevel);
    }


    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {
        defenseLevelLabel.text = $"+{oldValue} → {newValue}";
        ShowUpgradeFeedback($"Defense upgraded to Level {newLevel}!");
    }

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

        attackLevelLabel.text = $"Damage: {current} → {next}";
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
        if (attackLevelLabel == null || bank == null) return;
        UpdateAttackLabel(gunType, bank.SoldierAttack);
    }


    // 🔎 Called when gun actually changes (animations etc.)
    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        // You can add animation or feedback here if needed
    }

    private void ShowUpgradeFeedback(string message)
    {
        if (feedbackPrefab == null) return;

        // Instantiate feedback label
        TextMeshProUGUI label = Instantiate(feedbackPrefab, feedbackParent != null ? feedbackParent : transform);
        label.text = message;

        // Start animation coroutine
        StartCoroutine(AnimateFeedback(label));
    }

    private System.Collections.IEnumerator AnimateFeedback(TextMeshProUGUI label)
    {
        Color originalColor = label.color;
        Vector3 originalScale = label.rectTransform.localScale;
        Vector3 targetScale = originalScale * 1.2f;

        // Flash color
        label.color = feedbackFlashColor;

        float elapsed = 0f;
        while (elapsed < feedbackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / feedbackDuration;

            // Smooth bounce back
            label.rectTransform.localScale = Vector3.Lerp(targetScale, originalScale, t);

            // Move upward slightly
            label.rectTransform.localPosition += Vector3.up * Time.deltaTime * 20f;

            yield return null;
        }

        // Reset and destroy
        label.color = originalColor;
        Destroy(label.gameObject);
    }
}