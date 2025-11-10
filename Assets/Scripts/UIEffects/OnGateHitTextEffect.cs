using System.Collections;
using UnityEngine;

public class OnGateHitTextEffect : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private TMPro.TextMeshPro hitCounterText;
    [SerializeField] private float scaleMultiplier = 1.3f;
    [SerializeField] private float duration = 0.05f;

    private Vector3 defaultScale;
    private Coroutine feedbackRoutine;

    void Awake()
    {
        if (hitCounterText != null)
            defaultScale = hitCounterText.transform.localScale;
    }

    public void OnGateHit(Gate gate)
    {
        if (hitCounterText == null && gate != null)
            hitCounterText = gate.hitCounterText;

        if (hitCounterText == null) return;

        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);

        feedbackRoutine = StartCoroutine(AnimateHitFeedback());
    }

    private IEnumerator AnimateHitFeedback()
    {
        Transform textTransform = hitCounterText.transform;
        Vector3 targetScale = defaultScale * scaleMultiplier;
        float t = 0f;

        // Scale up
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = t / duration;
            textTransform.localScale = Vector3.Lerp(defaultScale, targetScale, lerp);
            yield return null;
        }

        // Scale down
        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = t / duration;
            textTransform.localScale = Vector3.Lerp(targetScale, defaultScale, lerp);
            yield return null;
        }

        textTransform.localScale = defaultScale;
    }
}
