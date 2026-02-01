using UnityEngine;
using Firebase.Analytics;
using System.Collections;

public class TestAnalytic : MonoBehaviour
{
    private void Start()
    {
        // Start the repeating coroutine
        StartCoroutine(FireTestEventRoutine());
    }

    private IEnumerator FireTestEventRoutine()
    {
        while (true)
        {
            // Log a simple test event
            FirebaseAnalytics.LogEvent("test_event");
            Debug.Log("[TestAnalytic] Fired test_event at " + Time.time);

            // Wait 20 seconds before firing again
            yield return new WaitForSeconds(20f);
        }
    }
}