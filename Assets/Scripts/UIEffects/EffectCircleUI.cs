using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EffectCircleUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image radialFillImage;   // Image: Filled → Radial360
    [SerializeField] private TextMeshProUGUI effectLabel;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animation")]
    [SerializeField] private float fadeDuration = 0.25f;
    [SerializeField] private float popScale = 1.15f;

    private bool popped;

    public void Initialize(string effectName, Color color)
    {
        effectLabel.text = effectName.ToUpperInvariant();
        radialFillImage.color = color;

        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        CoroutineManager.Instance.RunCoroutine(FadeCanvasGroup(0f, 1f, fadeDuration));

        radialFillImage.fillAmount = 0f;
        popped = false;
        transform.localScale = Vector3.one;
    }

    // Called by UI manager every frame with charge progress fraction [0..1]
    public void SetChargeFraction(float fraction)
    {
        fraction = Mathf.Clamp01(fraction);
        radialFillImage.fillAmount = fraction;

        if (!popped && fraction >= 1f)
        {
            popped = true;
            StartCoroutine(PopThenFadeOut());
        }
    }

    private IEnumerator PopThenFadeOut()
    {
        // quick pop
        transform.localScale = Vector3.one * popScale;
        yield return new WaitForSeconds(0.1f);

        // fade out and destroy
        yield return FadeCanvasGroup(1f, 0f, fadeDuration);
        gameObject.SetActive(false);
    }

    public void FadeOutAndDestroy()
    {
        if(gameObject!=null&& gameObject.activeSelf)
            StopAllCoroutines();
        CoroutineManager.Instance.RunCoroutine (FadeOutAndRemove());
    }

    private IEnumerator FadeOutAndRemove()
    {
        yield return FadeCanvasGroup(canvasGroup.alpha, 0f, fadeDuration);
        gameObject.SetActive(false);
    }

    private IEnumerator FadeCanvasGroup(float from, float to, float duration)
    {
        float t = 0f;
        canvasGroup.alpha = from;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        canvasGroup.alpha = to;
    }
}