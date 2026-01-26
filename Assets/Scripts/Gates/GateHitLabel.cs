using System.Collections;
using TMPro;
using UnityEngine;

public class GateHitLabel : MonoBehaviour, IGateValueReaction, IGateMaxReachedReaction, IGateHitCounterInitialized, IGateBehavior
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

    private int lastValue;
    private bool initialized;

    private bool vanishOnZero = true; // default for countdown gates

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

        if (value == 0 && vanishOnZero)
        {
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

    private IEnumerator PunchScale()
    {
        float time = 0f;
        Vector3 targetScale = originalScale * punchScale;

        while (time < punchDuration * 0.5f)
        {
            float t = time / (punchDuration * 0.5f);
            counterLabel.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            time += Time.deltaTime;
            yield return null;
        }

        time = 0f;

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

    private IEnumerator LerpNumber()
    {
        while (Mathf.Abs(displayedValue - targetValue) > 0.01f)
        {
            displayedValue = Mathf.Lerp(displayedValue, targetValue, Time.deltaTime * lerpSpeed);
            counterLabel.text = FormatNumber(Mathf.RoundToInt(displayedValue));
            yield return null;
        }

        displayedValue = targetValue;
        counterLabel.text = FormatNumber(targetValue);
    }

    // NEW: graceful max-reached finale
    public void OnGateMaxReached(int maxValue)
    {
        StopAllCoroutines();

        // Show the final value explicitly (no sign if you prefer exact max)
        counterLabel.text = FormatNumber(maxValue);
        counterLabel.transform.localScale = originalScale;

        CoroutineManager.Instance.RunCoroutine(MaxReachedFinale());
    }

    private IEnumerator MaxReachedFinale()
    {
        // brief punch
        float time = 0f;
        Vector3 targetScale = originalScale * punchScale;
        while (time < punchDuration * 0.5f)
        {
            float t = time / (punchDuration * 0.5f);
            counterLabel.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            time += Time.deltaTime;
            yield return null;
        }
        time = 0f;
        while (time < punchDuration * 0.5f)
        {
            float t = time / (punchDuration * 0.5f);
            counterLabel.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            time += Time.deltaTime;
            yield return null;
        }
        counterLabel.transform.localScale = originalScale;

        // quick vanish
        time = 0f;
        Vector3 startScale = counterLabel.transform.localScale;
        Vector3 zero = Vector3.zero;
        while (time < vanishDuration)
        {
            float t = time / vanishDuration;
            counterLabel.transform.localScale = Vector3.Lerp(startScale, zero, t);
            time += Time.deltaTime;
            yield return null;
        }
        counterLabel.transform.localScale = zero;

        // finally deactivate
        counterLabel.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    public void HitCounterInitialized(int currentHit, int maximumHits)
    {
        if (maximumCounterLabel != null)
            maximumCounterLabel.text = "+" + FormatNumber(maximumHits);
        if (counterLabel != null)
            counterLabel.text = FormatNumber(currentHit);

        vanishOnZero = currentHit > 0;
    }

    public void OnInitialize(Gate gate, InlineGateEffect info) { }
    public void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal) { }

    public void OnDisabled(Gate gate)
    {
        CoroutineManager.Instance.RunCoroutine(ScaleDownToZero());
    }

    private string FormatNumber(int value)
    {
        int absValue = Mathf.Abs(value);

        string formatted;
        if (absValue >= 1_000_000)
            formatted = (absValue / 1_000_000f).ToString("0.##") + "M";
        else if (absValue >= 1_000)
            formatted = (absValue / 1_000f).ToString("0.##") + "K";
        else
            formatted = absValue.ToString();

        return value < 0 ? "-" + formatted : "+" + formatted;
    }
}