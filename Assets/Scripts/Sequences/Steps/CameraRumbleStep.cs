using UnityEngine;
using System.Collections;

public class CameraRumbleStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [Header("Rumble Settings")]
    public float rumbleDuration = 2f;   // how long the rumble lasts
    public float rumbleInterval = 0.1f; // time between shakes
    public float rumbleStrength = 1f;   // shake intensity

    private Coroutine rumbleRoutine;

    public void Run()
    {
        IsFinished = true;
        IsSuccessful = true;

        if (rumbleRoutine != null)
            StopCoroutine(rumbleRoutine);

        rumbleRoutine = StartCoroutine(RumbleSequence());
    }

    public void Reset()
    {
        if (rumbleRoutine != null)
        {
            StopCoroutine(rumbleRoutine);
            rumbleRoutine = null;
        }

        IsFinished = false;
        IsSuccessful = false;
    }

    private IEnumerator RumbleSequence()
    {
        float elapsed = 0f;

        while (elapsed < rumbleDuration)
        {
            // Trigger a scaled shake using your CameraShake script
            CameraShake.Instance.ShakeScaled(rumbleStrength);

            yield return new WaitForSeconds(rumbleInterval);
            elapsed += rumbleInterval;
        }

        // Mark step as complete

        rumbleRoutine = null;
    }
}