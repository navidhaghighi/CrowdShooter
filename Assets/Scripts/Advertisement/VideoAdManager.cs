using System;
using UnityEngine;

public class VideoAdManager : MonoBehaviour
{
    private const string NoAdsKey = "no_ads_purchased";
    public static bool IsNoAdsEnabled => PlayerPrefs.GetInt(NoAdsKey, 0) == 1;

    public static void EnableNoAds()
    {
        PlayerPrefs.SetInt(NoAdsKey, 1);
        PlayerPrefs.Save();
    }

    private IVideoAdProvider provider;
    public static VideoAdManager Instance;

    private int adCounter = 0;

    void Awake()
    {
        Instance = this;

#if ADMOB
        provider = new AdMobVideoProvider("ca-app-pub-4736445966134809/1639299855");
#elif UNITY_ADS
        provider = new UnityAdsVideoProvider();
#elif TAPSELL
        provider = new TapsellRewardedAd();
#endif

        provider.Initialize();
        provider.LoadAd();          // load rewarded
        provider.LoadInterstitial(); // load interstitial
    }

    public void ShowAd()
    {
        ShowRewardedAd(() => { }, () => { });
    }

    public void ShowRewardedAd(Action onReward, Action onClosed)
    {
#if UNITY_EDITOR
        onReward?.Invoke(); // skip ad in editor
        return;
#endif
        Debug.Log("Attempting to show rewarded ad...");
        if (provider.IsAdReady())
        {
            provider.ShowAd(onReward, onClosed);
        }
        else
        {
            Debug.LogWarning("Rewarded ad not ready yet");
            onClosed?.Invoke();
        }
    }

    public void TryShowInterstitialAd(Action onClosed,bool forceShow = false)
    {
#if UNITY_EDITOR
        Debug.Log("Skipping interstitial in editor.");
        onClosed?.Invoke();
        return;
#endif
        if (IsNoAdsEnabled && !forceShow)
        {
            Debug.Log("Ads disabled via NoAds purchase.");
            onClosed?.Invoke();
            return;
        }

        if (forceShow)
        {
            adCounter = 0;
            ShowInterstitial(onClosed);
            return;
        }

        adCounter++;
        if (adCounter % 3 == 0)
        {
            ShowInterstitial(onClosed);
        }
        else
        {
            onClosed?.Invoke();
        }
    }

    private void ShowInterstitial(Action onClosed)
    {
        Debug.Log("Attempting to show interstitial ad...");
        if (provider.IsInterstitialReady())
        {
            provider.ShowInterstitialAd(onClosed);
        }
        else
        {
            Debug.LogWarning("Interstitial not ready yet");
        }
    }

    public void TryShowRewardedAd(Action onReward, Action onClosed, bool forceShow = false)
    {
#if UNITY_EDITOR
        onReward?.Invoke();
        return;
#endif
        if (IsNoAdsEnabled && !forceShow)
        {
            Debug.Log("Ads disabled via NoAds purchase.");
            onClosed?.Invoke();
            return;
        }

        if (forceShow)
        {
            adCounter = 0;
            ShowRewardedAd(onReward, onClosed);
            return;
        }

        adCounter++;
        if (adCounter % 3 == 0)
        {
            ShowRewardedAd(onReward, onClosed);
        }
        else
        {
            onClosed?.Invoke();
        }
    }
}