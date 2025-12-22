using UnityEngine;

public class DisableRepositionStep : MonoBehaviour, IGameplayStep
{
     private SoldierHerdController herdController;

    public bool IsFinished { get;  set; }
    public bool IsSuccessful { get; set; }

    public void Run()
    {

        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);


        // ✅ Turn off auto reposition
        herdController.AutoRepositionOnRemoval = false;

        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}