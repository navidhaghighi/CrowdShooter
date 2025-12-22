using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EffectUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI effectLabel;
    [SerializeField] private Slider effectSlider;
    [SerializeField] private Image fillImage;
    [SerializeField]
    private CanvasGroup canvasGroup;

    private float duration;
    private float remaining;
    private Color effectColor;

    public void Initialize(string effectName, float effectDuration, Color color)
    {
        effectLabel.text = effectName;
        duration = effectDuration;
        remaining = effectDuration;
        effectSlider.maxValue = duration;
        effectSlider.value = duration;
        effectColor = color;
        fillImage.color = color;

        // Start fully transparent, then fade in
        canvasGroup.alpha = 0f;
        StartCoroutine(FadeCanvasGroup(canvasGroup, 0f, 1f, 0.3f));
    }

    public void UpdateRemaining(float newRemaining)
    {
        remaining = Mathf.Clamp(newRemaining, 0f, duration);
        effectSlider.value = remaining;
    }

    public void FadeOutAndDestroy()
    {
        StartCoroutine(FadeOutAndRemove());
    }

    private IEnumerator FadeOutAndRemove()
    {
        yield return FadeCanvasGroup(canvasGroup, 1f, 0f, 0.3f);
        Destroy(gameObject);
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float t = 0f;
        cg.alpha = from;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        cg.alpha = to;
    }
}