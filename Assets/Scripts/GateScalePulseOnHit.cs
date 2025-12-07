using UnityEngine;
using System.Collections;

public class GateScalePulseOnHit : MonoBehaviour, IGateHitReaction,IHitReaction
{
    [SerializeField] private Transform targetTransform; // assign wagon mesh root
    [SerializeField] private float pulseScale = 1.15f;  // how big the pulse
    [SerializeField] private float pulseDuration = 0.2f;

    private Vector3 originalScale;
    private Coroutine pulseRoutine;

    void Awake()
    {
        if (targetTransform == null)
            targetTransform = transform;

        originalScale = targetTransform.localScale;
    }

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);

        pulseRoutine = StartCoroutine(PulseRoutine());
    }

    IEnumerator PulseRoutine()
    {
        float elapsed = 0f;
        Vector3 targetScale = originalScale * pulseScale;

        // Scale up
        while (elapsed < pulseDuration * 0.5f)
        {
            float t = elapsed / (pulseDuration * 0.5f);
            targetTransform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Scale down
        elapsed = 0f;
        while (elapsed < pulseDuration * 0.5f)
        {
            float t = elapsed / (pulseDuration * 0.5f);
            targetTransform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        targetTransform.localScale = originalScale;
        pulseRoutine = null;
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        if (pulseRoutine != null)
            StopCoroutine(pulseRoutine);

        pulseRoutine = StartCoroutine(PulseRoutine());
    }
}
