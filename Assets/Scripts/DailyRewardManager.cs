using UnityEngine;
using System;
using UnityEngine.UI;

public class DailyRewardManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject rewardPanel;
    public RTLTMPro.RTLTextMeshPro rewardAmountText;
    public GameObject cooldownPanel;

    [Header("Reward Settings")]
    public int baseReward = 500;
    public float multiplier = 1.2f; // daily growth factor
    public int maxStreakDays = 20;  // cap streak length
    public string rewardKey = "LastDailyReward";
    public string streakKey = "DailyRewardStreak";

    [Header("Claim Button")]
    public Button claimButton;
    public Image claimButtonImage;
    public Color claimedColor = new Color(0.5f, 0.5f, 0.5f); // grey

    [Header("Debug")]
    [Tooltip("Offset days for testing streaks without changing system clock")]
    public int fakeDayOffset = 0;

    private int currentReward;

    void Start()
    {
        CheckRewardAvailability();
    }

    DateTime GetToday()
    {
#if UNITY_EDITOR
        return DateTime.Now.Date.AddDays(fakeDayOffset);
#else
        return DateTime.Now.Date;
#endif
    }

    void CheckRewardAvailability()
    {
        string lastClaim = PlayerPrefs.GetString(rewardKey, "");
        DateTime lastClaimDate;

        int streak = PlayerPrefs.GetInt(streakKey, 0);
        DateTime today = GetToday();

        if (DateTime.TryParse(lastClaim, out lastClaimDate))
        {
            // Already claimed today
            if (lastClaimDate.Date == today)
            {
                rewardPanel.SetActive(false);
                cooldownPanel.SetActive(true);
                claimButton.interactable = false;
                if (claimButtonImage != null) claimButtonImage.color = claimedColor;
                return;
            }

            // Missed a day → reset streak
            if (lastClaimDate.Date < today.AddDays(-1))
            {
                streak = 0;
                PlayerPrefs.SetInt(streakKey, streak);
            }
        }

        // Calculate reward with multiplier, capped at maxStreakDays
        int effectiveStreak = Mathf.Clamp(streak, 0, maxStreakDays - 1);
        currentReward = Mathf.RoundToInt(baseReward * Mathf.Pow(multiplier, effectiveStreak));

        rewardPanel.SetActive(true);
        cooldownPanel.SetActive(false);
        rewardAmountText.text = $"+{currentReward}";

        // Reset button visuals
        claimButton.interactable = true;
        if (claimButtonImage != null) claimButtonImage.color = Color.white;
    }

    public void ClaimReward()
    {
        CoinBank.Instance.AddCoins(currentReward);

        PlayerPrefs.SetString(rewardKey, GetToday().ToString());

        // Increment streak, capped
        int streak = PlayerPrefs.GetInt(streakKey, 0);
        streak = Mathf.Min(streak + 1, maxStreakDays);
        PlayerPrefs.SetInt(streakKey, streak);

        rewardPanel.SetActive(false);
        cooldownPanel.SetActive(true);

        // Disable and grey out the claim button
        claimButton.interactable = false;
        if (claimButtonImage != null) claimButtonImage.color = claimedColor;
    }
}