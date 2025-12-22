using UnityEngine;
using TMPro;
using System.Collections;

public class GateHitLabel : MonoBehaviour, IGateValueReaction,IGateMaxReachedReaction,IGateHitCounterInitialized
{
    [SerializeField] private TextMeshPro counterLabel;
    [SerializeField] private TextMeshPro maximumCounterLabel;
    [SerializeField] private float punchScale = 1.5f;
    [SerializeField] private float punchDuration = 0.2f;
    [SerializeField] private float vanishDuration = 0.3f; // how long to shrink to zero
    [SerializeField] private float lerpSpeed = 10f;       // speed of number lerp

    private Vector3 originalScale;
    private int targetValue;
    private float displayedValue;

    // Track last received value to decide zero behavior
    private int lastValue;
    private bool initialized;

    void Awake()
    {
        if (counterLabel != null)
            originalScale = counterLabel.transform.localScale;

        displayedValue = targetValue = 0;
        lastValue = 0;
        initialized = false;
    }

    public void OnGateValueChanged(int value)
    {
        targetValue = value;
        StopAllCoroutines();

        if (value == 0)
        {
            // Snap text immediately to 0, then vanish
            displayedValue = 0;
            counterLabel.text = "0";
            CoroutineManager.Instance.RunCoroutine(ScaleDownToZero());
        }
        else
        {
            CoroutineManager.Instance.RunCoroutine(PunchScale());
            CoroutineManager.Instance.RunCoroutine(LerpNumber());
        }

        lastValue = value;
    }
    private System.Collections.IEnumerator PunchScale()
    {
        float time = 0f;
        Vector3 targetScale = originalScale * punchScale;

        // Scale up
        while (time < punchDuration * 0.5f)
        {
            float t = time / (punchDuration * 0.5f);
            counterLabel.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        time = 0f;

        // Scale down
        while (time < punchDuration * 0.5f)
        {
            float t = time / (punchDuration * 0.5f);
            counterLabel.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        counterLabel.transform.localScale = originalScale;
    }

    private IEnumerator ScaleDownToZero()
    {
        Debug.Log("ScaleDownToZero started");
        float time = 0f;
        Vector3 startScale = counterLabel.transform.localScale;
        Vector3 targetScale = Vector3.zero;

        while (time < vanishDuration)
        {
            float t = time / vanishDuration;
            counterLabel.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        counterLabel.transform.localScale = targetScale;
        counterLabel.text = "0";
        displayedValue = 0;
    }

    private System.Collections.IEnumerator LerpNumber()
    {
        while (Mathf.Abs(displayedValue - targetValue) > 0.01f)
        {
            displayedValue = Mathf.Lerp(displayedValue, targetValue, Time.deltaTime * lerpSpeed);
            counterLabel.text = Mathf.RoundToInt(displayedValue).ToString();
            yield return null;
        }

        displayedValue = targetValue;
        counterLabel.text = targetValue.ToString();
    }

    public void OnGateMaxReached(int maxValue)
    {
        counterLabel.gameObject.SetActive(false);
    }

    public void HitCounterInitialized(int currentHit, int maximumHits)
    {
        if(maximumCounterLabel!=null)
            maximumCounterLabel.text = "+" + maximumHits.ToString();
        if(counterLabel!=null)
            counterLabel.text = currentHit.ToString();
    }
}