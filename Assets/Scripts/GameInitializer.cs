using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField]
    private ShopManager shopManager;


    void Start()
    {
        InitializeShop();
    }

    public void InitializeShop()
    {
        IStoreProvider provider;
#if UNITY_EDITOR
        provider = new TestShopProvider();
#elif GOOGLEPLAY
        provider= new UnityIAPProvider();
#elif CAFEBAZAAR
        provider = new CafeBazaarProvider();
#elif MYKET
        provider = new MyketProvider();
#endif
        provider.Initialize();

        //cafebazaar , etc,...

        shopManager.InitializeShop(provider);
    }



}