using UnityEngine;
using TMPro;

public class GateHitLabel : MonoBehaviour, IGateValueReaction
{
    [SerializeField] private TextMeshPro counterLabel;
    [SerializeField] private float punchScale = 1.5f;
    [SerializeField] private float punchDuration = 0.2f;
    [SerializeField] private float vanishDuration = 0.3f; // how long to shrink to zero

    private Vector3 originalScale;

    void Awake()
    {
        if (counterLabel != null)
            originalScale = counterLabel.transform.localScale;
    }

    public void OnGateValueChanged(int value)
    {
        counterLabel.text = value.ToString();
        StopAllCoroutines();

        if (value == 0)
            StartCoroutine(ScaleDownToZero());
        else
            StartCoroutine(PunchScale());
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

    private System.Collections.IEnumerator ScaleDownToZero()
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
    }
}