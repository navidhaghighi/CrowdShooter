using UnityEngine;

public class StartShootingStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get;  set; }

    public void Run()
    {
        LevelContext.Instance.GetObject<GunController>(ContextObjectKeys.gunControllerKey).StartShooting();
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).AddHerdState( SoldierState.Shooting);

        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
