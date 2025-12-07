using UnityEngine;

public class ChangeShootDirection : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

    public TargetingSystem2D.TargetDirection newDirection;

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<GunController>(ContextObjectKeys.gunControllerKey).ChangeShootDirection(newDirection);
        IsFinished = true;
        IsSuccessful = true;
    }
}
