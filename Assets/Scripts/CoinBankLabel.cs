using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
public class CoinBankLabel : MonoBehaviour, ICoinTotalChangedReaction,IIncomeUpgradeReaction
{
    [SerializeField] private TextMeshProUGUI coinLabel;           // Assign in Inspector
    [SerializeField] private CanvasGroup labelGroup;   // Assign the parent CanvasGroup
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine fadeCoroutine;
    [SerializeField]
    private TextMeshProUGUI incomeLevelLabel;
    [SerializeField]
    private TextMeshProUGUI incomeCostLabel;
    [SerializeField]
    private UpgradeLimitConfig limitConfig;
    [SerializeField]    
    private GameObject incomeUpgradeLockParent;
    [SerializeField]
    private LevelLoader levelLoader;

    private void UpdateLabel(int newTotal)
    {
        if (coinLabel != null)
        {
            coinLabel.text = newTotal.ToString();
        }

        if (labelGroup != null)
        {
            // Restart fade-in if already fading
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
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

    private bool initialized = false;

    public void OnCoinTotalChanged(int newTotal)
    {
        // Format coin count with 2 decimals
        string formattedTotal;
        if (newTotal >= 1_000_000)
            formattedTotal = (newTotal / 1_000_000f).ToString("0.00") + "M";
        else if (newTotal >= 1_000)
            formattedTotal = (newTotal / 1_000f).ToString("0.00") + "K";
        else
            formattedTotal = newTotal.ToString();

        // Always update text
        if (coinLabel != null)
            coinLabel.text = formattedTotal;

        // First call is baseline, don’t fade
        if (!initialized)
        {
            initialized = true;
            return;
        }

        // Subsequent changes can fade
        if (labelGroup != null)
        {
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(FadeInLabel());
        }
    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        if (incomeLevelLabel != null)
            incomeLevelLabel.text = $"{currentLevel} -> {currentLevel+1}";

        if (incomeCostLabel != null && SoldierBank.Instance != null)
        {
            var costConfig = SoldierBank.Instance.GetCostConfig();
            int cost = costConfig.GetIncomeCost(currentLevel);
            incomeCostLabel.text = $"{cost}";
        }

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = currentLevel >= limits.maxIncomeUpgrade;
        incomeUpgradeLockParent.SetActive(locked);
    }

    public void OnIncomeInitialized(int level)
    {
        if (incomeLevelLabel != null)
            incomeLevelLabel.text = $"{level} -> {level+1}";

        if (incomeCostLabel != null && SoldierBank.Instance != null)
        {
            var costConfig = SoldierBank.Instance.GetCostConfig();
            int cost = costConfig.GetIncomeCost(level);
            incomeCostLabel.text = $"{cost}";
        }

        var limits = limitConfig.GetLimits(levelLoader.GetCurrentPlanet());
        bool locked = level >= limits.maxIncomeUpgrade;
        incomeUpgradeLockParent.SetActive(locked);
    }
}
