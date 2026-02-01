using NUnit.Framework.Interfaces;
using PoolakeyDemo;
using System.Linq;
using UnityEngine;

public class ShopManager:MonoBehaviour
{
    [SerializeField]
    private GameObject noAdsPanelRoot;
    [SerializeField]
    private GameObject noAdsButton;
    private IStoreProvider store;
    [SerializeField]
    private ShopItem[] shopItems;

    [SerializeField]
    private GameObject shopUIRoot;
    public void InitializeShop(IStoreProvider provider)
    {
        store = provider;
        store.OnPurchaseSucceeded += HandleSuccess;
        store.PurchaseFailed += HandleFailure; // updated to match interface
       // noAdsButton.SetActive(!VideoAdManager.IsNoAdsEnabled);
    }

    public void OpenShop()
    {
        shopUIRoot.SetActive(true);
        FirebaseManager.LogShopOpen();
    }

    public void Buy(string productId)
    {
        // updated to match interface
        FirebaseManager.LogPurchaseAttempt(productId);
        store.Buy(productId);
    }

    private void HandleSuccess(string productId) 
    {
        if (productId == "no_ads") // match your actual product ID
        {
            noAdsPanelRoot.SetActive(false);
            noAdsButton.SetActive(false);
            VideoAdManager.EnableNoAds();
            FirebaseManager.LogPurchase(productId, 0); // or log as a feature unlock
            return;
        }

        Debug.LogWarning("Purchase successful, now consuming: " + productId);
        //use await if you need the result 
        CoinBank.Instance.AddCoins(shopItems.FirstOrDefault(x => x.itemId == productId).coinAmount);
        FirebaseManager.LogPurchase(productId, shopItems.FirstOrDefault(x => x.itemId == productId).coinAmount);
        int currentCoins = PlayerPrefs.GetInt("player_coins", 0);

    }

    public void OnConsumeComplete(bool success)
    {
        if (success)
        {
            Debug.LogError("Consumption succesful: ");

        }
        else
        {
            Debug.LogError("Consumption failed: ");
        }
    }


    private void HandleFailure(string productId, string reason) =>
        Debug.LogError($"Purchase failed: {productId}, {reason}");
}