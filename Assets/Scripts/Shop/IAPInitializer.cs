using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour, IStoreListener
{
    private IStoreController storeController;
    private IExtensionProvider storeExtensions;

    // Replace with your real product IDs (must match the store consoles)
    public const string GoldProductId = "gold_100";
    public const string DiamondProductId = "diamond_50";

    void Start()
    {
        var module = StandardPurchasingModule.Instance();
        var builder = ConfigurationBuilder.Instance(module);

        builder.AddProduct(GoldProductId, ProductType.Consumable);
        builder.AddProduct(DiamondProductId, ProductType.Consumable);

        UnityPurchasing.Initialize(this, builder);
    }

    // IStoreListener — success
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        storeController = controller;
        storeExtensions = extensions;
        Debug.Log("IAP initialized.");
    }

    // IStoreListener — failure (new v5 signature includes 'message')
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"IAP init failed: {error} | {message}");
    }

    // Some 5.x versions still call the legacy single-parameter method internally.
    // Keeping this overload avoids compile/runtime mismatches across minor versions.
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"IAP init failed: {error}");
    }

    // Purchase result
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var id = args.purchasedProduct.definition.id;
        Debug.Log($"Purchase successful: {id}");

        if (id == GoldProductId)
        {
            // Grant gold
        }
        else if (id == DiamondProductId)
        {
            // Grant diamonds
        }

        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
    {
        Debug.LogError($"Purchase failed: {product.definition.id} | {reason}");
    }

    // Public API for UI buttons
    public void Buy(string productId)
    {
        if (storeController == null)
        {
            Debug.LogWarning("StoreController not ready yet.");
            return;
        }
        storeController.InitiatePurchase(productId);
    }
}