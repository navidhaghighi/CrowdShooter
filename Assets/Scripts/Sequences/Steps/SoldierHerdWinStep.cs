using UnityEngine;

public class SoldierHerdOnWin : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).OnLevelWon();
        IsFinished = true;
        IsSuccessful = true;
    }


}
