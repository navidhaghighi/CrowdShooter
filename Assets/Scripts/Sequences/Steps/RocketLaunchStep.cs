using System.Collections;
using UnityEngine;

public class RocketLaunchStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get;  set; }
    public bool IsSuccessful { get; set; }

    [SerializeField] private string rocketControllerKey = "SpaceshipLauncher";

    private SpaceshipLauncher rocketLauncher;
    [SerializeField]
    private float delay;

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        // ✅ Get the rocket launcher component from LevelContext
        rocketLauncher = LevelContext.Instance.GetObject<SpaceshipLauncher>(rocketControllerKey);

        if (rocketLauncher == null)
        {
            Debug.LogError("RocketLaunchStep: No rocket launcher found in LevelContext!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        // Call launch on the external component
        rocketLauncher.Launch();
        StartCoroutine(SuccessDelay());
    }

    private IEnumerator SuccessDelay()
    {
        yield return new WaitForSeconds(delay);
        IsFinished = true;
        IsSuccessful = true;
    }

    // Callback when launch completes
    private void OnLaunchFinished(bool success)
    {
        IsFinished = true;
        IsSuccessful = success;
    }
}