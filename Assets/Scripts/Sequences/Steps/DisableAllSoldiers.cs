using UnityEngine;

public class DisableAllSoldiersStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).DisableAllSoldiers();
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).RemoveHerdState(SoldierState.Running);
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).AddHerdState(SoldierState.Idle);

        IsSuccessful = true;
        IsFinished = true;  
    }



}
