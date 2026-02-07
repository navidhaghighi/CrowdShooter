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

    // shared counter for "every Nth time"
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
        provider.LoadAd();
    }

    public void ShowAd()
    {
        ShowRewardedAd(() => { }, () => { });
    }

    public void ShowRewardedAd(Action onReward, Action onClosed)
    {
        Debug.Log("Attempting to show rewarded ad...");
        if (provider.IsAdReady())
        {
            provider.ShowAd(onReward, onClosed);
        }
        else
        {
            Debug.LogWarning("Ad not ready yet");
            onClosed?.Invoke(); // fail-safe
        }
    }

    /// <summary>
    /// Conditionally shows an ad every 3rd call, unless forceShow is true.
    /// If forceShow is true, the ad is shown immediately and the counter resets.
    /// </summary>
    public void TryShowRewardedAd(Action onReward, Action onClosed, bool forceShow = false)
    {
#if UNITY_EDITOR
        onReward?.Invoke(); // skip ad in editor
        return;
#endif
        if (IsNoAdsEnabled&&!forceShow)
        {
            Debug.Log("Ads disabled via NoAds purchase.");
            onClosed?.Invoke(); // skip ad
            return;
        }

        if (forceShow)
        {
            Debug.LogWarning("force show true ");
            adCounter = 0;
            ShowRewardedAd(onReward, onClosed);
            return;
        }

        adCounter++;
        if (adCounter % 3 == 0)
        {
            Debug.LogWarning("adCounter divided true");

            ShowRewardedAd(onReward, onClosed);
        }
        else
        {
            Debug.LogWarning("onClosed?.Invoke()");

            onClosed?.Invoke();
        }
    }
}