using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using System.Collections.Generic;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    private void Awake()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                Crashlytics.IsCrashlyticsCollectionEnabled = true;

                LogEvent("game_start");
            }
        });
    }

    public static void LogEvent(string eventName, Dictionary<string, object> parameters = null)
    {
#if UNITY_EDITOR
        return;
#endif
        try
        {
            if (string.IsNullOrEmpty(eventName))
                return;

            if (parameters == null || parameters.Count == 0)
            {
                FirebaseAnalytics.LogEvent(eventName);
            }
            else
            {
                List<Parameter> firebaseParams = new List<Parameter>();
                foreach (var kvp in parameters)
                {
                    switch (kvp.Value)
                    {
                        case int intVal:
                            firebaseParams.Add(new Parameter(kvp.Key, intVal));
                            break;
                        case float floatVal:
                            firebaseParams.Add(new Parameter(kvp.Key, floatVal));
                            break;
                        case double doubleVal:
                            firebaseParams.Add(new Parameter(kvp.Key, doubleVal));
                            break;
                        default:
                            firebaseParams.Add(new Parameter(kvp.Key, kvp.Value.ToString()));
                            break;
                    }
                }

                FirebaseAnalytics.LogEvent(eventName, firebaseParams.ToArray());
            }
        }
        catch (System.Exception)
        {
            // Optional: log to Crashlytics or console
        }
    }

    public static void LogPurchaseAttempt(string productId)
    {
        LogEvent("purchase_attempted", new Dictionary<string, object>
        {
            { "productId", productId }
        });
    }

    public static void LogLevelStart(string levelName)
    {
        LogEvent("level_start", new Dictionary<string, object>
        {
            { "level_name", levelName }
        });
    }

    public static void LogShopOpen()
    {
        LogEvent("shop_open");
    }

    public static void LogPurchase(string productId, int coins)
    {
        LogEvent("purchase", new Dictionary<string, object>
        {
            { "product_id", productId },
            { "coins", coins }
        });
    }
}