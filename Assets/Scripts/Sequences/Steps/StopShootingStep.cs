using UnityEngine;

public class StopShootingStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get;    set; }

    public bool IsSuccessful { get;      set; }

    public void Reset()
    {
    }

    public void Run()
    {
        GunController.Instance.StopShooting();
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).RemoveHerdState(SoldierState.Shooting);
        IsFinished = true;
        IsSuccessful = true;
    }
}
