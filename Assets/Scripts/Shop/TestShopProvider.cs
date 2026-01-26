using UnityEngine;

// A simple fake provider for testing shop functionality
public class TestShopProvider : IStoreProvider
{
    public bool IsInitialized { get; private set; }

    // Events required by IStoreProvider
    public event System.Action<string> OnPurchaseSucceeded;
    public event System.Action<string, string> PurchaseFailed;

    public void Initialize()
    {
        // Simulate initialization
        Debug.Log("TestShopProvider initialized (Fake Store).");
        IsInitialized = true;
    }

    public void Buy(string productId)
    {
        Debug.Log($"TestShopProvider: Simulating purchase of {productId}");

        // Simulate a fake purchase result after a short delay
        // In Editor you can just immediately succeed or fail
        bool success = true; // flip this to false to simulate failure

        if (success)
        {
            Debug.Log($"TestShopProvider: Purchase succeeded for {productId}");
            OnPurchaseSucceeded?.Invoke(productId);
        }
        else
        {
            Debug.Log($"TestShopProvider: Purchase failed for {productId}");
            PurchaseFailed?.Invoke(productId, "Simulated failure");
        }
    }
}