using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using TMPro;

public class RewardedVideoAd : MonoBehaviour
{
    [Header("UI References")]
    public Button adButton;
    public TextMeshProUGUI timerLabel;

    [Header("Settings")]
    public int cooldownMinutes = 5;
    private float cooldownTime;
    private bool isCooldownActive;

    private const string NextAdTimeKey = "NextAdTime";

    private void Start()
    {
        adButton.onClick.AddListener(ShowAd);

        // Check if a cooldown was saved
        if (PlayerPrefs.HasKey(NextAdTimeKey))
        {
            long savedUnixTime = long.Parse(PlayerPrefs.GetString(NextAdTimeKey));
            long currentUnixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            if (savedUnixTime > currentUnixTime)
            {
                cooldownTime = savedUnixTime - currentUnixTime;
                StartCooldown(resume: true);
            }
        }
        else
        {
            adButton.interactable = true;
            timerLabel.gameObject.SetActive(false);
        }
    }

    public void ShowAd()
    {
        if (isCooldownActive) return;

        Debug.Log("Showing rewarded video ad...");
        VideoAdManager.Instance.ShowRewardedAd(() =>
        {
            CoinBank.Instance.AddCoins(100);
            StartCooldown();
        },
        () =>
        {
            Debug.Log("Ad failed or closed without reward.");
        });
    }

    private void StartCooldown(bool resume = false)
    {
        if (!resume)
        {
            cooldownTime = cooldownMinutes * 60f;
            long nextAdUnixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)cooldownTime;
            PlayerPrefs.SetString(NextAdTimeKey, nextAdUnixTime.ToString());
            PlayerPrefs.Save();
        }

        isCooldownActive = true;
        adButton.interactable = false;
        timerLabel.gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(CooldownTimer());
    }

    private IEnumerator CooldownTimer()
    {
        while (cooldownTime > 0)
        {
            int minutes = Mathf.FloorToInt(cooldownTime / 60f);
            int seconds = Mathf.FloorToInt(cooldownTime % 60f);
            timerLabel.text = $"{minutes:D2}:{seconds:D2}";

            yield return new WaitForSeconds(1f);
            cooldownTime -= 1f;
        }

        isCooldownActive = false;
        adButton.interactable = true;
        timerLabel.gameObject.SetActive(false);

        PlayerPrefs.DeleteKey(NextAdTimeKey);
    }
}