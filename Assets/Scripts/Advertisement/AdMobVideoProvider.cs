using GoogleMobileAds.Api;
using System;
using System.Collections.Generic;
using UnityEngine;

public class AdMobVideoProvider : IVideoAdProvider
{
    private RewardedAd rewardedAd;
    private string adUnitId;

    private string interstitialId = "ca-app-pub-3940256099942544/1033173712"; // TEST ID, replace with your own
    private InterstitialAd interstitial;

    public AdMobVideoProvider(string adUnitId = "ca-app-pub-4736445966134809/1639299855") // test rewarded ID
    {
        this.adUnitId = adUnitId;
    }

    public void Initialize()
    {
        MobileAds.Initialize(initStatus =>
        {


            // Register your test device(s)
            List<string> testDeviceIds = new List<string>() { "94E193CDE4A3523C7A81552BEAB0AED1" };

            RequestConfiguration requestConfiguration = new RequestConfiguration
            {
                TestDeviceIds = testDeviceIds
            };

            MobileAds.SetRequestConfiguration(requestConfiguration);
           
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

    // --- Interstitial methods ---
    public void LoadInterstitial()
    {
        AdRequest request = new AdRequest();

        InterstitialAd.Load(interstitialId, request, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Failed to load interstitial: " + error);
                return;
            }

            interstitial = ad;

            // Attach lifecycle events
            interstitial.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Interstitial closed.");
                LoadInterstitial(); // preload next
            };

            interstitial.OnAdFullScreenContentFailed += (AdError adError) =>
            {
                Debug.LogError("Interstitial failed to show: " + adError);
                LoadInterstitial();
            };
        });
    }

    public bool IsInterstitialReady()
    {
        return interstitial != null;
    }

    public void ShowInterstitialAd(Action onClosed)
    {
        if (IsInterstitialReady())
        {
            interstitial.Show();
            interstitial.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
        }
        else
        {
            Debug.LogWarning("Interstitial not ready.");
            onClosed?.Invoke();
        }
    }

}