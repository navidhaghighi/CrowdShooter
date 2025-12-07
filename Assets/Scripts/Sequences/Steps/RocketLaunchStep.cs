using UnityEngine;

public class RocketLaunchStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    [SerializeField] private string rocketControllerKey = "RocketController";

    private RocketController rocketLauncher;

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        // ✅ Get the rocket launcher component from LevelContext
        rocketLauncher = LevelContext.Instance.GetObject<RocketController>(rocketControllerKey);

        if (rocketLauncher == null)
        {
            Debug.LogError("RocketLaunchStep: No rocket launcher found in LevelContext!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        // Call launch on the external component
        rocketLauncher.Launch(OnLaunchFinished);
    }

    // Callback when launch completes
    private void OnLaunchFinished(bool success)
    {
        IsFinished = true;
        IsSuccessful = success;
    }
}