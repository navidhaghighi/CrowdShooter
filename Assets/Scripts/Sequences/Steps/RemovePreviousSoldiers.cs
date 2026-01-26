using UnityEngine;

public class RemovePreviousSoldiers : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        SoldierHerdController herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        herd.RemoveAllSoldiers();
        IsFinished = true;
        IsSuccessful = true;
    }


}
