using UnityEngine;
using System.Collections;

public class ScaleDownOnDeath : MonoBehaviour, IDeathReaction,IGateValueReaction
{
    [Header("Scale Down Settings")]
    [SerializeField] private float duration = 1f; // Time to scale down
    [SerializeField] private AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
    [SerializeField]
    private GameObject meshObject;
    // Optional curve for easing (e.g. ease-in/out)

    public void OnDeath()
    {
        CoroutineManager.Instance.RunCoroutine(ScaleDownCoroutine());
    }

    public void OnGateValueChanged(int value)
    {
        if (value == 0)
        {
            CoroutineManager.Instance.RunCoroutine(ScaleDownCoroutine());
        }
    }

    private IEnumerator ScaleDownCoroutine()
    {
        Vector3 startScale = meshObject. transform.localScale;
        Vector3 targetScale = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float easedT = curve.Evaluate(t); // apply curve for smoother motion
            if(meshObject!=null)
            meshObject.transform.localScale = Vector3.Lerp(startScale, targetScale, easedT);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Ensure final scale is exactly zero
        if (meshObject != null)

            meshObject.transform.localScale = targetScale;
    }
}