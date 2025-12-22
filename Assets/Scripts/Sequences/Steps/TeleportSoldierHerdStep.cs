using UnityEngine;
using System.Collections;

public class TeleportSoldierHerdStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [SerializeField] private string targetKey;          // key for target transform in LevelContext
    [SerializeField] private float lerpDuration = 0.5f; // time for scale down/up

    private Transform target;
    private SoldierHerdController herdController;
    private Coroutine runningRoutine;

    public void Run()
    {
        // Reset flags
        IsFinished = false;
        IsSuccessful = false;

        // Get references from LevelContext
        target = LevelContext.Instance.GetObject<Transform>(targetKey);
        herdController = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);

        if (target == null || herdController == null)
        {
            Debug.LogError("[TeleportSoldierHerdStep] Missing target or herdController.");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        // Start teleport coroutine
        runningRoutine = StartCoroutine(TeleportRoutine());
    }

    public void Reset()
    {
        if (runningRoutine != null)
        {
            StopCoroutine(runningRoutine);
            runningRoutine = null;
        }
        IsFinished = false;
        IsSuccessful = false;
    }

    private IEnumerator TeleportRoutine()
    {
        Transform herdTransform = herdController.transform;
        Vector3 originalScale = herdTransform.localScale;

        // 1. Scale down
        yield return LerpScale(herdTransform, originalScale, Vector3.zero, lerpDuration);

        // 2. Move herd to target position/rotation
        herdTransform.position = target.position;
        herdTransform.rotation = target.rotation;

        // 3. Scale up
        yield return LerpScale(herdTransform, Vector3.zero, originalScale, lerpDuration);

        // Done
        IsFinished = true;
        IsSuccessful = true;
    }

    private IEnumerator LerpScale(Transform t, Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            t.localScale = Vector3.Lerp(from, to, progress);
            yield return null;
        }
        t.localScale = to;
    }
}