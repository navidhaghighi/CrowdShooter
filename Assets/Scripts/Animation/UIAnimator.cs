using System.Collections;
using UnityEngine;

public static class UIAnimator
{
    public static void LerpPosition(MonoBehaviour host, Transform target, Vector3 offset, float duration)
    {
        host.StartCoroutine(LerpPositionRoutine(target, offset, duration));
    }

    private static IEnumerator LerpPositionRoutine(Transform target, Vector3 offset, float duration)
    {
        Vector3 startPos = target.localPosition;
        Vector3 endPos = startPos + offset;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            target.localPosition = Vector3.Lerp(startPos, endPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.localPosition = endPos;
    }
}
