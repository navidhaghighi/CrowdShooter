using UnityEngine;

public class HerdAimStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string herdKey ;
    [SerializeField] private string targetKey; // e.g. "Boss"

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(herdKey);
        var target = LevelContext.Instance.GetObject<Transform>(targetKey);

        if (herd == null || target == null)
        {
            Debug.LogWarning("HerdAimStep: Missing herd or target!");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        herd.AimAllSoldiersAt(target.position);

        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
