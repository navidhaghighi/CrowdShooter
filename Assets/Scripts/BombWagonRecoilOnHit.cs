using UnityEngine;
using System.Collections;

public class BombWagonRecoilOnHit : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private Transform visualTransform; // assign wagon mesh child
    [SerializeField] private float recoilDistance = 0.5f;
    [SerializeField] private float recoilDuration = 0.15f;
    [SerializeField] private float returnDuration = 0.25f;

    private Coroutine recoilRoutine;

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (recoilRoutine != null)
            StopCoroutine(recoilRoutine);

        recoilRoutine = StartCoroutine(RecoilRoutine());
    }

    IEnumerator RecoilRoutine()
    {
        Vector3 startPos = visualTransform.localPosition;
        Vector3 recoilPos = startPos - Vector3.forward * recoilDistance;

        float elapsed = 0f;
        while (elapsed < recoilDuration)
        {
            float t = elapsed / recoilDuration;
            visualTransform.localPosition = Vector3.Lerp(startPos, recoilPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Spring return
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            float t = elapsed / returnDuration;
            visualTransform.localPosition = Vector3.Lerp(recoilPos, startPos, Mathf.SmoothStep(0f, 1f, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        visualTransform.localPosition = startPos;
        recoilRoutine = null;
    }
}
