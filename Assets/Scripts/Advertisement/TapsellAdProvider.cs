#if TAPSELL
using TapsellPlusSDK;
using TapsellPlusSDK.models;
#endif
using UnityEngine;
using System;

public class TapsellRewardedAd : IVideoAdProvider
{
    private string appKey = "ofcgbaitjqihbfltlrtqtrnjnlfebtlnjeipgpkmpqroikdhtklnralgdatipesothqhst";
    private string zoneId = "69822323d0107d45edd0a45e";

    private bool adReady = false;
    private string responseId = null;

    private Action rewardCallback;
    private Action closeCallback;

    public TapsellRewardedAd(string adUnitId = "69822323d0107d45edd0a45e") // test rewarded ID
    {
        this.zoneId = adUnitId;
    }

    public void Initialize()
    {
        Debug.LogWarning("TapsellPlus plugin initialize");
#if TAPSELL
        TapsellPlus.Initialize(appKey, OnInitializeSuccess, OnInitializeFailed);
#endif
    }

    private void OnInitializeSuccess(string message)
    {
        Debug.Log("TapsellPlus initialized: " + message);
    }
#if TAPSELL
    private void OnInitializeFailed(TapsellPlusAdNetworkError error)
    {
        Debug.LogError("TapsellPlus failed to initialize: " + error.ErrorMessage);
    }
#endif

    public void LoadAd()
    {
        adReady = false;
        responseId = null;
#if TAPSELL
        TapsellPlus.RequestRewardedVideoAd(zoneId,
            (response) =>
            {
                adReady = true;
                responseId = response.responseId;
                Debug.Log("TapsellPlus ad loaded: " + responseId);
            },
            (error) =>
            {
                adReady = false;
                Debug.LogError("TapsellPlus ad failed to load: " + error.message);
            });
#endif
    }

    public bool IsAdReady()
    {
        return adReady && !string.IsNullOrEmpty(responseId);
    }

    public void ShowAd(Action onReward, Action onClosed)
    {
#if UNITY_EDITOR
        onReward?.Invoke();
        onClosed?.Invoke();
        return;
#elif TAPSELL
        if (!IsAdReady())
        {
            Debug.LogWarning("TapsellPlus ad not ready");
            onClosed?.Invoke();
            return;
        }

        rewardCallback = onReward;
        closeCallback = onClosed;

        TapsellPlus.ShowRewardedVideoAd(responseId,
            (onAdOpened) => {
                Debug.Log("TapsellPlus ad opened");
            },
            (onRewarded) => {
                Debug.Log("TapsellPlus ad rewarded");
                rewardCallback?.Invoke();
            },
            (onAdClosed) => {
                Debug.Log("TapsellPlus ad closed");
                closeCallback?.Invoke();
                adReady = false;
                responseId = null;
                LoadAd(); // request next ad
            },
            (onShowError) => {
                Debug.LogError("TapsellPlus ad show error: " + onShowError.errorMessage);
                closeCallback?.Invoke();
                adReady = false;
                responseId = null;
                LoadAd(); // try again after error
            });
#endif 
    }

    public void ShowInterstitialAd(Action onClosed)
    {
        throw new NotImplementedException();
    }

    public bool IsInterstitialReady()
    {
        throw new NotImplementedException();
    }

    public void LoadInterstitial()
    {
        throw new NotImplementedException();
    }
}