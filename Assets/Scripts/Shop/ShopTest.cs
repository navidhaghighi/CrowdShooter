using UnityEngine;

public class ShopTest : MonoBehaviour
{
    private IStoreProvider storeProvider;

    void Start()
    {
        // Swap in TestShopProvider for local testing
        storeProvider = new TestShopProvider();
        storeProvider.OnPurchaseSucceeded += OnPurchaseSucceeded;
        storeProvider.PurchaseFailed += OnPurchaseFailed;

        storeProvider.Initialize();
    }

    public void BuyCoins()
    {
        storeProvider.Buy("coins_100");
    }

    private void OnPurchaseSucceeded(string productId)
    {
        Debug.Log($"ShopTest: Purchase succeeded for {productId}");
        // Grant coins here
    }

    private void OnPurchaseFailed(string productId, string reason)
    {
        Debug.LogError($"ShopTest: Purchase failed for {productId}, reason: {reason}");
    }
}
