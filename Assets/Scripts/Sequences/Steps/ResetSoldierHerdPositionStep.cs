using UnityEngine;

public class ResetSoldierHerdPosition : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).ResetSpawnPoint();
        IsFinished = true;
        IsSuccessful = true;    
    }
}
