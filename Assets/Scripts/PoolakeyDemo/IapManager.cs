using System;
using System.Collections;
using System.Threading.Tasks;
#if CAFEBAZAAR
using Bazaar.Data;
using Bazaar.Poolakey;
using Bazaar.Poolakey.Data;
#endif
using UnityEngine;

namespace PoolakeyDemo
{
    public class IapManager : MonoBehaviour
    {
        public static IapManager Instance;
        [field: SerializeField] public PoolakiData Data { get; set; }
#if CAFEBAZAAR
        private Payment _payment;
#endif

        private Func<string, Task> _onPurchaseSuccess = null;
        private Action<bool> _onPurchaseFailure = null;
        private void Awake()
        {
#if CAFEBAZAAR
            Instance = this;
            var securityCheck = SecurityCheck.Enable(Data.RsaKey);
            Debug.LogWarning("initing with this RSA key: " + Data.RsaKey);

            var paymentConfiguration = new PaymentConfiguration(securityCheck);
            _payment = new Payment(paymentConfiguration);

            Debug.Log("IAP Manager Awake this is the paymetnt " + _payment);
#endif
        }

        private IEnumerator Start()
        {
            yield return null;
#if CAFEBAZAAR
            yield return _payment.Connect(OnPaymentConnectSuccess);
#endif
        }

        private void OnDestroy()
        {
#if CAFEBAZAAR
            _payment.Disconnect();
#endif
        }
#if CAFEBAZAAR
        private void OnPaymentConnectSuccess(Result<bool> result)
        {
            Debug.Log($"Payment connected: {result.ToString()}");
        }
#endif

        public async Task Purchase(string productId, Action<bool,string> onComplete)
        {
#if CAFEBAZAAR
            Result<PurchaseInfo> result = Result<PurchaseInfo>.GetDefault();
            try
            {
                Debug.Log($"Purchasing product: {productId}");
                result = await _payment.Purchase(productId);
                Debug.Log($"purchase result: {result.message}, status: {result.status},{result.data.purchaseState}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Purchase failed: {ex.Message}");
            }

            if (result.status == Status.Success)
            {
                Debug.Log(result.data.ToString());
                var token = result.data.purchaseToken;
                PlayerPrefs.SetString(productId, token);
                onComplete.Invoke(true,productId);
                return;
            }

            onComplete?.Invoke(false,productId);
#endif
        }

        public async Task PurchaseWithCallBack(string productId, Func<string, Task> onSuccess = null,
            Action<bool> onFailure = null)
        {
#if CAFEBAZAAR

            Debug.Log($"Purchasing product: {productId}");
            _onPurchaseFailure = onFailure;
            _onPurchaseSuccess = onSuccess;
            var result = await _payment.Purchase(productId, onComplete: OnComplete);
            Debug.Log($"purchase result: {result.message}, status: {result.status},{result.data.purchaseState}");
#endif

        }
#if CAFEBAZAAR
        private void OnComplete(Result<PurchaseInfo> result)
        {
            if (result.status != Status.Success)
            {
                _onPurchaseFailure?.Invoke(result.status==Status.Canceled);
                _onPurchaseFailure = null;
                _onPurchaseSuccess = null;
                return;
            }

            Debug.Log(result.data.ToString());
            var token = result.data.purchaseToken;
            PlayerPrefs.SetString(result.data.productId, token);
            _onPurchaseSuccess?.Invoke(result.data.productId);
            _onPurchaseFailure = null;
            _onPurchaseSuccess = null;
        }

#endif
        public async Task GetPurchases()
        {
#if CAFEBAZAAR
            Debug.Log($"Getting purchases");
            var result = await _payment.GetPurchases();
            Debug.Log($"{result.message}, {result.stackTrace}");
            result.data.ForEach(p =>
            {
                Debug.Log(p.ToString());
                if (PlayerPrefs.HasKey(p.productId))
                    return;
                PlayerPrefs.SetString(p.productId, p.purchaseToken);
            });
#endif
        }
#if CAFEBAZAAR
        public async Task ConsumePurchase(string productId, Action<bool> onComplete = null)
        {
            Debug.Log($"consuming purchase: {productId}");
            if (PlayerPrefs.HasKey(productId))
                Debug.Log("Not purchased");
            var purchaseToken = PlayerPrefs.GetString(productId);
            var result = await _payment.Consume(purchaseToken);
            if (result.status == Status.Success)
            {
                Debug.Log(result.data.ToString());
                PlayerPrefs.DeleteKey(productId);
                onComplete?.Invoke(true);
                return;
            }

            onComplete?.Invoke(false);
        }
#endif



    }
}