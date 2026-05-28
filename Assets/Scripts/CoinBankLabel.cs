using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using RTLTMPro;

public class CoinBankLabel : MonoBehaviour, ICoinTotalChangedReaction, IIncomeUpgradeReaction
{
    [SerializeField] private RTLTextMeshPro coinLabel;           // Assign in Inspector
    [SerializeField] private CanvasGroup labelGroup;              // Assign the parent CanvasGroup
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine fadeCoroutine;
    private bool initialized = false;

    [Header("Income UI")]
    [SerializeField] private TextMeshProUGUI incomeLevelLabel;
    [SerializeField] private TextMeshProUGUI incomeCostLabel;
    [SerializeField] private GameObject incomeCoinIcon;           // ✅ new field for coin icon
    [SerializeField] private Image incomeImage;                   // ✅ new field for income image

    [SerializeField] private UpgradeLimitConfig limitConfig;
    [SerializeField] private GameObject incomeUpgradeLockParent;
    [SerializeField] private LevelLoader levelLoader;

    private void UpdateLabel(int newTotal)
    {
        if (coinLabel != null)
        {
            coinLabel.text = newTotal.ToString();
        }

        if (labelGroup != null)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(FadeInLabel());
        }
    }

    private IEnumerator FadeInLabel()
    {
        labelGroup.alpha = 0f;
        labelGroup.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            labelGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }

        labelGroup.alpha = 1f;
    }

    public void OnCoinTotalChanged(int newTotal)
    {
        string formattedTotal;
        if (newTotal >= 1_000_000)
            formattedTotal = (newTotal / 1_000_000f).ToString("0.00") + "M";
        else if (newTotal >= 1_000)
            formattedTotal = (newTotal / 1_000f).ToString("0.00") + "K";
        else
            formattedTotal = newTotal.ToString();

        if (coinLabel != null)
            coinLabel.text = formattedTotal;

        if (!initialized)
        {
            initialized = true;
            return;
        }

        if (labelGroup != null)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(FadeInLabel());
        }
    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        if (incomeLevelLabel != null)
            incomeLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{currentLevel}";

        if (incomeCostLabel != null && SoldierBank.Instance != null)
        {
            var costConfig = SoldierBank.Instance.GetCostConfig();
            int cost = costConfig.GetIncomeCost(currentLevel);
            incomeCostLabel.text = $"{cost}";
        }

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = currentLevel >= limits.maxIncomeUpgrade;
        incomeUpgradeLockParent.SetActive(locked);

        ApplyIncomeLockState(locked);
    }

    public void OnIncomeInitialized(int level)
    {
        var localizedString = new LocalizedString("UI_Txt", "level");

        if (incomeLevelLabel != null)
            incomeLevelLabel.text = $"{localizedString.GetLocalizedString()}\n{level}";

        if (incomeCostLabel != null && SoldierBank.Instance != null)
        {
            var costConfig = SoldierBank.Instance.GetCostConfig();
            int cost = costConfig.GetIncomeCost(level);
            incomeCostLabel.text = $"{cost}";
        }

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxIncomeUpgrade;
        incomeUpgradeLockParent.SetActive(locked);

        ApplyIncomeLockState(locked);
    }

    // -------------------------
    // Utility
    // -------------------------

    private void ApplyIncomeLockState(bool locked)
    {
        if (incomeImage != null)
        {
            var color = incomeImage.color;
            color.a = locked ? 0.4f : 1f;
            incomeImage.color = color;
        }

        if (incomeCostLabel != null)
            incomeCostLabel.gameObject.SetActive(!locked);

        if (incomeCoinIcon != null)
            incomeCoinIcon.SetActive(!locked);
    }
}