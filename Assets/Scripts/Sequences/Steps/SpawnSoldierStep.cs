using UnityEngine;

public class SpawnSoldierStep : MonoBehaviour, IGameplayStep
{
    public GunDatabase gunDatabase;
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        SoldierHerdController herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        SoldierBank bank = LevelContext.Instance.GetObject<SoldierBank>(ContextObjectKeys.soldierBankKey);
            herd.SpawnSoldiers(bank.TotalSoldiers,true);
        IsFinished = true;
        IsSuccessful = true;
        
    }
}
