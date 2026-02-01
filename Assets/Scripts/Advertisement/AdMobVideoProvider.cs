using GoogleMobileAds.Api;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AdMobVideoProvider : IVideoAdProvider
{
    private RewardedAd rewardedAd;
    private string adUnitId;

    public AdMobVideoProvider(string adUnitId = "ca-app-pub-3940256099942544/5224354917") // test rewarded ID
    {
        this.adUnitId = adUnitId;
    }

    public void Initialize()
    {
        MobileAds.Initialize(initStatus =>
        {
#if TEST_GAME

            // Register your test device(s)
            List<string> testDeviceIds = new List<string>() { "840A151604CA09B30BA1B879E11BE5D5" };

            RequestConfiguration requestConfiguration = new RequestConfiguration
            {
                TestDeviceIds = testDeviceIds
            };

            MobileAds.SetRequestConfiguration(requestConfiguration);


#endif
            LoadAd(); // preload
        });
    }

    public void LoadAd()
    {
        if (string.IsNullOrEmpty(adUnitId))
        {
            return;
        }

        AdRequest request = new AdRequest();

        RewardedAd.Load(adUnitId, request, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                return;
            }

            if (ad == null)
            {
                return;
            }

            rewardedAd = ad;

            // Attach lifecycle callbacks for more logging
            rewardedAd.OnAdFullScreenContentOpened += () =>
            {
            };

            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                LoadAd(); // preload next
            };

            rewardedAd.OnAdFullScreenContentFailed += (AdError error2) =>
            {
                LoadAd();
            };

            rewardedAd.OnAdImpressionRecorded += () =>
            {
            };

            rewardedAd.OnAdClicked += () =>
            {
            };
        });
    }

    public bool IsAdReady()
    {
        bool ready = rewardedAd != null && rewardedAd.CanShowAd();
        return ready;
    }

    public void ShowAd(Action onReward, Action onClosed)
    {
        if (!IsAdReady())
        {
            return;
        }

        rewardedAd.Show((Reward reward) =>
        {
            onReward?.Invoke();
        });

        // Already attached callbacks in LoadAd, but we can log here too
        rewardedAd.OnAdFullScreenContentClosed += () =>
        {
            onClosed?.Invoke();
        };

        rewardedAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            onClosed?.Invoke();
        };
    }
}