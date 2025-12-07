using System.Collections;
using UnityEngine;

public class WaitUntilHerdReachedTargetStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private SoldierHerdController herdController;
    private Transform target;

    [SerializeField] private float zThreshold = 1.5f; // configurable distance threshold on Z axis

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        // ✅ Get herd and target from LevelContext
        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        target = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.launchPadKey);

        if (herdController == null || target == null)
        {
            Debug.LogError("WaitUntilHerdReachedTargetStep: Missing herdController or target!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        StartCoroutine(CheckHerdReachedTarget());
    }

    private IEnumerator CheckHerdReachedTarget()
    {
        yield return new WaitUntil(() =>
        {
            if (herdController == null || target == null) return false;

            var soldiers = herdController.GetAllSoldiers();
            if (soldiers == null || soldiers.Count == 0) return false;

            foreach (var soldier in soldiers)
            {
                if (soldier == null) continue;

                float zDiff = Mathf.Abs(soldier.transform.position.z - target.position.z);
                if (zDiff <= zThreshold)
                {
                    return true; // ✅ any soldier close enough on Z axis
                }
            }

            return false;
        });

        IsFinished = true;
        IsSuccessful = true;
    }
}