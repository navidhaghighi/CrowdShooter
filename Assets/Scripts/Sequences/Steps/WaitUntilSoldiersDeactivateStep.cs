using System.Collections;
using UnityEngine;

public class WaitUntilAllSoldiersDeactivatedStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private SoldierHerdController herdController;

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);

        if (herdController == null)
        {
            Debug.LogError("WaitUntilAllSoldiersDeactivatedStep: Missing herdController!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        StartCoroutine(CheckAllSoldiersDeactivated());
    }

    private IEnumerator CheckAllSoldiersDeactivated()
    {
        yield return new WaitUntil(() =>
        {
            var soldiers = herdController.GetAllSoldiers();
            if (soldiers == null || soldiers.Count == 0) return true; // no soldiers left

            foreach (var soldier in soldiers)
            {
                if (soldier != null && soldier.IsVisible()) // still active/visible
                    return false;
            }
            return true;
        });

        IsFinished = true;
        IsSuccessful = true;
    }
}