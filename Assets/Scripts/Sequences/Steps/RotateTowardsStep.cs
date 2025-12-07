using System.Collections;
using UnityEngine;

public class RotateTowardsStep : MonoBehaviour, IGameplayStep
{
    [Header("Context Keys")]
    [SerializeField] private string sourceKey;   // e.g. "SoldierHerdController"
    [SerializeField] private string targetKey;   // e.g. "Boss"

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 180f; // degrees per second
    [SerializeField] private float angleThreshold = 1f;  // stop when within this angle

    private Transform sourceTransform;
    private Transform targetTransform;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        var sourceObj = LevelContext.Instance.GetObject<MonoBehaviour>(sourceKey);
        var targetObj = LevelContext.Instance.GetObject<MonoBehaviour>(targetKey);

        if (sourceObj == null || targetObj == null)
        {
            Debug.LogWarning($"RotateTowardsStep: Missing source ({sourceKey}) or target ({targetKey})");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        sourceTransform = sourceObj.transform;
        targetTransform = targetObj.transform;

        StartCoroutine(RotateRoutine());
    }

    private IEnumerator RotateRoutine()
    {
        while (true)
        {
            Vector3 direction = (targetTransform.position - sourceTransform.position).normalized;
            if (direction == Vector3.zero) break;

            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            sourceTransform.rotation = Quaternion.RotateTowards(
                sourceTransform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            float angle = Quaternion.Angle(sourceTransform.rotation, targetRotation);
            if (angle <= angleThreshold)
                break;

            yield return null;
        }

        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
