using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using System.Collections.Generic;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    private void Awake()
    {
        // Initialize Firebase when the game starts
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                Debug.Log("Firebase is ready!");

                // Enable Analytics
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);

                // Enable Crashlytics
                Crashlytics.IsCrashlyticsCollectionEnabled = true;

                // Example: log a startup event
                FirebaseAnalytics.LogEvent("game_start");
            }
            else
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    /// <summary>
    /// Logs a Firebase Analytics event with optional parameters.
    /// </summary>
    /// <param name="eventName">The name of the event (e.g., "level_start").</param>
    /// <param name="parameters">Dictionary of key/value pairs for event parameters.</param>
    public static void LogEvent(string eventName, Dictionary<string, object> parameters = null)
    {
        try
        {


            if (string.IsNullOrEmpty(eventName))
            {
                Debug.LogWarning("FirebaseManager.LogEvent called with empty eventName!");
                return;
            }

            if (parameters == null || parameters.Count == 0)
            {
                // Log event without parameters
                FirebaseAnalytics.LogEvent(eventName);
                Debug.Log($"[Firebase] Event logged: {eventName}");
            }
            else
            {
                // Convert dictionary into Firebase parameters
                List<Parameter> firebaseParams = new List<Parameter>();
                foreach (var kvp in parameters)
                {
                    if (kvp.Value is int intVal)
                        firebaseParams.Add(new Parameter(kvp.Key, intVal));
                    else if (kvp.Value is float floatVal)
                        firebaseParams.Add(new Parameter(kvp.Key, floatVal));
                    else if (kvp.Value is double doubleVal)
                        firebaseParams.Add(new Parameter(kvp.Key, doubleVal));
                    else
                        firebaseParams.Add(new Parameter(kvp.Key, kvp.Value.ToString()));
                }

                FirebaseAnalytics.LogEvent(eventName, firebaseParams.ToArray());
                Debug.Log($"[Firebase] Event logged: {eventName} with {parameters.Count} parameters");
            }
        }
        catch (System.Exception)
        {

        }
    }


    public static void LogPurchaseAttempt(string productId)
    {
        FirebaseAnalytics.LogEvent("purchase_attempted",
            new Parameter("productId", productId));

    }

    // Example helper method to log custom events
    public static void LogLevelStart(string levelName)
    {
        FirebaseAnalytics.LogEvent("level_start", new Parameter("level_name", levelName));
    }

    public static void LogShopOpen()
    {
        FirebaseAnalytics.LogEvent("shop_open");
    }

    public static void LogPurchase(string productId, int coins)
    {
        FirebaseAnalytics.LogEvent("purchase",
            new Parameter("product_id", productId),
            new Parameter("coins", coins));
    }
}