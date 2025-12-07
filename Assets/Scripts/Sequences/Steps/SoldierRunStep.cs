using UnityEngine;
using System.Linq;

public class SoldierRunStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private SoldierHerdController herdController;
    [SerializeField] private float runSpeedMultiplier = 0.2f;
    [SerializeField] private float maxRunDistance = 50f;
    [SerializeField] private string targetKey;

    private Vector3 startPos;
    private Transform target;
    private bool isRunning;
    [SerializeField] private float reachDistance = 1.5f;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        target = LevelContext.Instance.GetObject<Transform>(targetKey);

        if (herdController == null || target == null)
        {
            Debug.LogError("SoldierRunStep missing herdController or target reference!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        startPos = herdController.transform.position;
        herdController.AddHerdState(SoldierState.Running);

        // Rotate herd + all soldiers toward target
        herdController.AimAllSoldiersAt(target.position);

        isRunning = true;
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        isRunning = false;
        IsFinished = false;
        IsSuccessful = false;

        if (herdController != null)
            herdController.RemoveHerdState(SoldierState.Running);
    }

    private void Update()
    {
        if (!isRunning || herdController == null || target == null || !herdController.gameObject.activeSelf) return;

        // Only move along Z axis toward target
        float step = herdController.moveSpeed * runSpeedMultiplier * Time.deltaTime;
        Vector3 pos = herdController.transform.position;

        if (target.position.z > pos.z)
            pos.z += step; // move forward
        else
            pos.z -= step; // move backward if target is behind

        herdController.transform.position = pos;

        // Continuously rotate soldiers toward target
        herdController.AimAllSoldiersAt(target.position);

        float distanceTravelled = Mathf.Abs(pos.z - startPos.z);

        // ✅ Check if ALL soldiers are within reachDistance on Z axis
        bool allSoldiersReached = herdController.GetAllSoldiers()
            .All(s => s != null && Mathf.Abs(s.transform.position.z - target.position.z) <= reachDistance);

        // Finish when all soldiers reach target OR max distance exceeded
        if (distanceTravelled >= maxRunDistance || allSoldiersReached)
        {
            isRunning = false;
            herdController.RemoveHerdState(SoldierState.Running);
            IsSuccessful = allSoldiersReached;
        }
    }
}