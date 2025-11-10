using UnityEngine;
using System.Collections;

public class BombWagonShakeOnHit : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private Transform targetTransform; // assign wagon root or visual
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.1f;

    private Vector3 originalPosition;
    private Coroutine shakeRoutine;

    void Awake()
    {
        if (targetTransform == null)
            targetTransform = transform;

        originalPosition = targetTransform.localPosition;
    }

    public void OnGateHit(Gate gate)
    {
        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            targetTransform.localPosition = originalPosition + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        targetTransform.localPosition = originalPosition;
    }
}
