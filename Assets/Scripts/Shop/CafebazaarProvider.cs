using NUnit.Framework.Interfaces;
using PoolakeyDemo;

public class CafeBazaarProvider : IStoreProvider
{
    public bool IsInitialized { get; private set; }

    public event System.Action<string> OnPurchaseSucceeded;
    public event System.Action<string, string> PurchaseFailed; // matches interface

    public void Initialize()
    {
        // Call into Android plugin to init Bazaar SDK
        IsInitialized = true;
    }

    public void Buy(string productId)   // must match interface
    {
        // Call into Android plugin to start purchase flow
        IapManager.Instance.Purchase(productId, OnPurchaseResult);
    }

    // Callback from Android plugin
    private void OnPurchaseResult(bool success,string productId)
    {
        if (success)
        {
#if CAFEBAZAAR
            IapManager.Instance.ConsumePurchase(productId);
#endif
            OnPurchaseSucceeded?.Invoke(productId);
        }
        else
            PurchaseFailed?.Invoke(productId, "false"); // use renamed event
    }
}