using UnityEngine;

public class UnregisterAllTargetsStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        TargetingSystem2D.UnregisterAllTargets();
        IsFinished = true;
        IsSuccessful = true;
    }
}
