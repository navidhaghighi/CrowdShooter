public interface IStoreProvider
{
    void Initialize();
    void Buy(string productId);

    event System.Action<string> OnPurchaseSucceeded;
    event System.Action<string, string> PurchaseFailed; // renamed
}