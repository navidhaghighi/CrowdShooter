using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField]
    private ShopManager shopManager;


    void Awake()
    {
        IStoreProvider provider;
#if UNITY_EDITOR
        provider = new TestShopProvider();
#elif GOOGLEPLAY
        provider= new UnityIAPProvider();
#elif CAFEBAZAAR
        provider = new CafeBazaarProvider();
#endif
        provider.Initialize();

        //cafebazaar , etc,...

        shopManager.InitializeShop(provider);
    }

}