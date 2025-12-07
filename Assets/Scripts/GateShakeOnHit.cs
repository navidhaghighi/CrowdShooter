using UnityEngine;
using System.Collections;

public class GateShakeOnHit : MonoBehaviour, IGateHitReaction,IHitReaction
{
    [SerializeField] private Transform targetTransform; // assign wagon root or visual
    [SerializeField] private float shakeDuration = 0.25f;
    [SerializeField] private float shakeMagnitude = 0.2f;
    [SerializeField] private float returnSpeed = 8f; // spring return speed

    private Vector3 originalPosition;
    private Coroutine shakeRoutine;

    void Awake()
    {
        if (targetTransform == null)
            targetTransform = transform;

        originalPosition = targetTransform.localPosition;
    }

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        Vector3 startPosition = targetTransform.localPosition;
        float elapsed = 0f;

        // Quick stylized jolt (horizontal offset)
        while (elapsed < shakeDuration)
        {
            float offset = Mathf.Sin(elapsed * 40f) * shakeMagnitude;
            targetTransform.localPosition = startPosition + new Vector3(offset, 0f, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Smooth spring return to original
        while (Vector3.Distance(targetTransform.localPosition, startPosition) > 0.001f)
        {
            targetTransform.localPosition = Vector3.Lerp(
                targetTransform.localPosition,
                startPosition,
                Time.deltaTime * returnSpeed
            );
            yield return null;
        }

        targetTransform.localPosition = startPosition;
        shakeRoutine = null;
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeRoutine());
    }
}
