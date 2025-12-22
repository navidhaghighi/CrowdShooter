using UnityEngine;

public class SoldierStopRunningStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).RemoveHerdState(SoldierState.Running);
        IsFinished = true;
        IsSuccessful = true;
    }
}
