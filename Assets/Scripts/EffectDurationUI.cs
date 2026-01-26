using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EffectDurationUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI effectLabel;
    [SerializeField] private Slider durationSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private CanvasGroup canvasGroup;

    public void Initialize(string effectName, Color color)
    {
        effectLabel.text = effectName.ToUpperInvariant();
        fillImage.color = color;

        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
    }

    public void SetRemaining(float remaining, float duration)
    {
        durationSlider.maxValue = duration;
        durationSlider.value = remaining;
    }

    public void FadeOutAndDestroy()
    {
        CoroutineManager.Instance.RunCoroutine(FadeOutAndRemove());
    }

    private IEnumerator FadeOutAndRemove()
    {
        float t = 0f;
        float startAlpha = canvasGroup.alpha;
        while (t < 0.25f)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t / 0.25f);
            yield return null;
        }
        Destroy(gameObject);
    }
}