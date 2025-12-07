using UnityEngine;

public class StopShootingStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

    public void Reset()
    {
    }

    public void Run()
    {
        GunController.Instance.StopShooting();
        IsFinished = true;
        IsSuccessful = true;
    }
}
