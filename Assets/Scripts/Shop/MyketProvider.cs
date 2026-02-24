#if MYKET
using MyketPlugin;
#endif
using NUnit.Framework.Interfaces;
using PoolakeyDemo;

public class MyketProvider : IStoreProvider
{
    public bool IsInitialized { get; private set; }

    public event System.Action<string> OnPurchaseSucceeded;
    public event System.Action<string, string> PurchaseFailed; // matches interface

    string[] skus = { "com.galaxywar.starter"
                , "com.galaxywar.standard"
                , "com.galaxywar.mega"
                , "com.galaxywar.no_ads"
                , "com.galaxywar.premium"
#if TEST_GAME
, "com.galaxywar.test"
#endif

    };

    public void Initialize()
    {
#if MYKET
        // Call into Android plugin to init Myket SDK
        var key = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCxWRLem0+fg/8I/yJfXFvqRcGfnl4PqldNkzCtRq15AHK3rF0fTKcYPcFEeHZnKoYtGNU/yaH7OPUGrRJnhxon/S3V1ZiqQkzHwaMcYwWAXUWnUSPLVfNxF5aiN7lIcTUMdhVn5JXA2f1yAotmvXLsKQw6qj0ywLDGBm71Oo6l0QIDAQAB";
        MyketIAB.init(key);
        MyketIAB.querySkuDetails(skus);
        UnityEngine.Debug.Log("MyketProvider initialized (Myket Store).");
        UnityEngine.Debug.Log("This is IABEventManager success event  ");
        UnityEngine.Debug.Log($"past event subscription "); 

        IsInitialized = true;
#endif
    }

    public void Buy(string productId)   // must match interface
    {
#if MYKET
        // Call into Android plugin to start purchase flow
        MyketIAB.purchaseProduct(productId);
#endif
    }
#if MYKET
    // Callback from Android plugin
    private void OnPurchaseResult(MyketPurchase purchase)
    {
        UnityEngine.Debug.Log($"MyketProvider OnPurchaseResult called with success for productId={purchase.ProductId}");
        OnPurchaseSucceeded?.Invoke(purchase.ProductId);
    }
#endif
}