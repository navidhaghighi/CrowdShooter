using UnityEngine;
using static TargetingSystem2D;

public class RotateHerdStep : MonoBehaviour, IGameplayStep
{
    [Header("Direction")]
    [SerializeField] private TargetDirection targetDirection = TargetDirection.Forward;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        SoldierHerdController herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        if (herdController == null || herdController.SoldierCount == 0)
        {
            IsFinished = true;
            IsSuccessful = false;
            Debug.LogWarning("RotateHerdStep: HerdController missing or empty.");
            return;
        }

        herdController.RotateHerd(targetDirection);

        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}