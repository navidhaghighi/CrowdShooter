using System;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdMobVideoProvider : IVideoAdProvider
{
    private RewardedAd rewardedAd;
    private string adUnitId;

    public AdMobVideoProvider(string adUnitId = "ca-app-pub-3940256099942544/5224354917") // test ID
    {
        this.adUnitId = adUnitId;
    }

    public void Initialize()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob initialized");
            LoadAd(); // preload
        });
    }

    public void LoadAd()
    {
        if (string.IsNullOrEmpty(adUnitId))
        {
            Debug.LogError("AdMob adUnitId is not set!");
            return;
        }

        AdRequest request = new AdRequest(); // no Builder in v10
        RewardedAd.Load(adUnitId, request, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogError($"Failed to load rewarded ad: {error}");
                return;
            }

            if (ad == null)
            {
                Debug.LogError("RewardedAd load returned null.");
                return;
            }

            Debug.Log("AdMob rewarded ad loaded");
            rewardedAd = ad;
        });
    }

    public bool IsAdReady()
    {
        return rewardedAd != null && rewardedAd.CanShowAd();
    }

    public void ShowAd(Action onReward, Action onClosed)
    {
        if (!IsAdReady())
        {
            Debug.LogWarning("AdMob rewarded ad not ready");
            return;
        }

        rewardedAd.Show((Reward reward) =>
        {
            Debug.Log($"User earned reward: {reward.Amount} {reward.Type}");
            onReward?.Invoke();
        });

        // In v10, you don’t have OnAdClosed. Instead, use FullScreenContent callbacks:
        rewardedAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Ad closed");
            onClosed?.Invoke();
            LoadAd(); // preload next
        };

        rewardedAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError($"Ad failed to show: {error}");
            onClosed?.Invoke();
            LoadAd();
        };
    }
}