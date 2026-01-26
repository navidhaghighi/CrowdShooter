using System.Collections.Generic;
using UnityEngine;

public class LogAnalyticEventStep : MonoBehaviour, IGameplayStep
{
    [Header("Analytics Event Settings")]
    [Tooltip("Name of the Firebase event to log")]
    public string eventName = "default_event";

    [Tooltip("Parameters for the event (key/value pairs)")]
    public List<AnalyticsParameter> parameters = new List<AnalyticsParameter>();

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        try
        {
            // Build a dictionary of parameters
            var paramDict = new Dictionary<string, object>();
            foreach (var param in parameters)
            {
                if (!string.IsNullOrEmpty(param.key))
                    paramDict[param.key] = param.value;
            }

            // Log event to Firebase
            FirebaseManager.LogEvent(eventName, paramDict);

        }
        catch (System.Exception)
        {

        }
        finally
        {

            IsSuccessful = true;
            IsFinished = true;
        }
    }
}

[System.Serializable]
public class AnalyticsParameter
{
    public string key;
    public string value;
}