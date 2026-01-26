using UnityEngine;

public class RefreshUpgradeLocks : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<SoldierUpgradeUI>("SoldierUpgradeUI").RefreshLocksForCurrentLevel();
        IsSuccessful = true;
        IsFinished = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

}
