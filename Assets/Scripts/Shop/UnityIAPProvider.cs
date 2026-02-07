using UnityEngine;
using UnityEngine.Purchasing;

public class UnityIAPProvider : IStoreProvider, IStoreListener
{
    private IStoreController storeController;
    private IExtensionProvider storeExtensions;

    public const string StarterItemProductId = "com.galaxywar.starter";
    public const string StandardItemProductId = "com.galaxywar.standard";
    public const string PremiumItemProductId = "com.galaxywar.premium";
    public const string MegaItemProductId = "com.galaxywar.mega";
    public const string NoAdsProductId = "com.galaxywar.no_ads";

    public event System.Action<string> OnPurchaseSucceeded;
    public event System.Action<string, string> PurchaseFailed; // matches interface

    public void Initialize()
    {
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(StarterItemProductId, ProductType.Consumable);
        builder.AddProduct(StandardItemProductId, ProductType.Consumable);
        builder.AddProduct(PremiumItemProductId, ProductType.Consumable);
        builder.AddProduct(MegaItemProductId, ProductType.Consumable);
        builder.AddProduct(NoAdsProductId, ProductType.Consumable);

        UnityPurchasing.Initialize(this, builder);
    }

    public void Buy(string productId)
    {
        if (storeController == null)
        {
            Debug.LogWarning("StoreController not ready yet.");
            return;
        }
        storeController.InitiatePurchase(productId);
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        storeController = controller;
        storeExtensions = extensions;
        Debug.Log("IAP initialized successfully.");
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"IAP init failed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"IAP init failed: {error} | {message}");
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var id = args.purchasedProduct.definition.id;
        Debug.Log($"Purchase successful: {id}");

        OnPurchaseSucceeded?.Invoke(id);

        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
    {
        Debug.LogError($"Purchase failed: {product.definition.id} | {reason}");
        PurchaseFailed?.Invoke(product.definition.id, reason.ToString()); // use renamed event
    }
}