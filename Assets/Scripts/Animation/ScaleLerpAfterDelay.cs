using UnityEngine;
using System.Collections;

public class ScaleLerpAfterDelay : MonoBehaviour
{
    [Header("Target Settings")]
    public Vector3 targetScale = new Vector3(2f, 2f, 2f); // desired scale
    public float delay = 1f;                               // seconds before lerp starts
    public float lerpDuration = 2f;                        // how long the lerp takes

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
        StartCoroutine(LerpScaleAfterDelay());
    }

    private IEnumerator LerpScaleAfterDelay()
    {
        // Wait for the delay
        yield return new WaitForSeconds(delay);

        float elapsed = 0f;
        while (elapsed < lerpDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / lerpDuration;

            // Smooth interpolation (ease in/out)
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(initialScale, targetScale, t);
            yield return null;
        }

        // Ensure final scale is exactly the target
        transform.localScale = targetScale;
    }
}