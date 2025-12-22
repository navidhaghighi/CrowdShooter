using System.Collections;
using UnityEngine;

public class MoveHerdToTargetStep : MonoBehaviour, IGameplayStep
{
    [Header("References")]
    private Transform soldierHerd;   // herd root transform
    private Transform targetPoint;   // target to move toward

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stopDistance = 0.1f;

    public bool IsFinished { get;  set; }
    public bool IsSuccessful { get; set; }

    private bool isRunning;

    public void Run()
    {
        var herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        soldierHerd = herdController?.transform;
        targetPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.herdTargetBeginningKey);

        if (soldierHerd == null || targetPoint == null)
        {
            Debug.LogWarning("MoveHerdToTargetStep: Missing references!");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        // ✅ Tell herd to start run animation
        herdController.RemoveHerdState(SoldierState.Idle);

        herdController.AddHerdState(SoldierState.Running);

        isRunning = true;
        StartCoroutine(MoveRoutine(herdController));
    }

    private IEnumerator MoveRoutine(SoldierHerdController herdController)
    {
        while (isRunning)
        {
            Vector3 direction = (targetPoint.position - soldierHerd.position);
            float distance = direction.magnitude;

            if (distance > stopDistance)
            {
                Vector3 step = direction.normalized * moveSpeed * Time.deltaTime;
                soldierHerd.position += step;
            }
            else
            {
                // ✅ Stop run animation when target reached
                herdController.RemoveHerdState(SoldierState.Running);

                IsSuccessful = true;
                IsFinished = true;
                isRunning = false;
            }

            yield return null;
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        isRunning = false;
    }
}
