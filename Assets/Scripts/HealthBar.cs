using UnityEngine;
using System.Collections;

public class HealthBar : MonoBehaviour
{
    [Header("Bar Layers")]
    public SpriteRenderer fillBar;
    public SpriteRenderer whiteBar;
    public SpriteRenderer backgroundBar;

    [Header("Fade Settings")]
    public float fadeDuration = 0.2f;
    public float visibleDuration = 1.5f;

    private float fullWidth;
    private Vector3 originalLocalPos;
    private Coroutine fadeRoutine;
    private float currentHealthPercent = 1f;

    void Awake()
    {
        fullWidth = fillBar.size.x;
        originalLocalPos = fillBar.transform.localPosition;

        SetAlpha(0f); // Start fully invisible
    }

    public void SetHealth(float current, float max)
    {
        float newPercent = Mathf.Clamp01(current / max);

        // Update fill bar immediately
        fillBar.size = new Vector2(fullWidth * newPercent, fillBar.size.y);
        float offset = (fullWidth - fillBar.size.x) * 0.5f;
        fillBar.transform.localPosition = originalLocalPos - new Vector3(offset, 0f, 0f);

        // Animate white bar to match fill bar
        if (whiteBar != null)
            StartCoroutine(AnimateWhiteBar(currentHealthPercent, newPercent));

        currentHealthPercent = newPercent;

        // Fade in all bars
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeInThenOut());
    }

    private IEnumerator AnimateWhiteBar(float fromPercent, float toPercent)
    {
        if (float.IsNaN(fromPercent) || float.IsNaN(toPercent) || float.IsNaN(fullWidth) || fullWidth <= 0f)
        {
            Debug.LogWarning("HealthBar: Invalid input to AnimateWhiteBar");
            yield break;
        }

        yield return new WaitForSeconds(0.1f);

        float t = 0f;
        float duration = 0.3f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Lerp(fromPercent, toPercent, Mathf.Clamp01(t / duration));
            float width = fullWidth * lerp;
            whiteBar.size = new Vector2(width, whiteBar.size.y);
            float offset = (fullWidth - width) * 0.5f;
            whiteBar.transform.localPosition = originalLocalPos - new Vector3(offset, 0f, 0f);
            yield return null;
        }

        float finalWidth = fullWidth * toPercent;
        whiteBar.size = new Vector2(finalWidth, whiteBar.size.y);
        whiteBar.transform.localPosition = originalLocalPos - new Vector3((fullWidth - finalWidth) * 0.5f, 0f, 0f);
    }


    private IEnumerator FadeInThenOut()
    {
        yield return FadeToAlpha(1f, fadeDuration);
        yield return new WaitForSeconds(visibleDuration);
        yield return FadeToAlpha(0f, fadeDuration);
    }

    private IEnumerator FadeToAlpha(float targetAlpha, float duration)
    {
        float startAlpha = fillBar.color.a;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            SetAlpha(lerp);
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        if (fillBar != null)
        {
            Color c = fillBar.color;
            fillBar.color = new Color(c.r, c.g, c.b, alpha);
        }

        if (whiteBar != null)
        {
            Color c = whiteBar.color;
            whiteBar.color = new Color(c.r, c.g, c.b, alpha);
        }

        if (backgroundBar != null)
        {
            Color c = backgroundBar.color;
            backgroundBar.color = new Color(c.r, c.g, c.b, alpha);
        }
    }
}
