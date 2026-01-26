using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash Instance;

    [Header("Default Flash Settings")]
    public Image flashImage;
    [Range(0f, 1f)] public float consistentAlpha = 0.3f;
    public float flashDuration = 0.2f;
    public float flashInterval = 0.2f;
    public int flashCount = 3;
    public float fadeOutDuration = 0.5f;

    private Coroutine flashRoutine;

    private void Start()
    {
        Instance = this;
    }

    /// <summary>
    /// Start a continuous ping-pong flash until stopped.
    /// </summary>
    public void StartContinuousFlash(Color color, float duration, float interval)
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(ContinuousFlashSequence(color, duration, interval));
    }

    /// <summary>
    /// Start a finite flash sequence (once or a few times, then fade out).
    /// </summary>
    public void StartFlashOnce(Color color, float duration, float interval, int count, float fadeOut)
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashOnceSequence(color, duration, interval, count, fadeOut));
    }

    /// <summary>
    /// Stop any ongoing flash immediately.
    /// </summary>
    public void StopFlash()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        flashImage.color = new Color(0f, 0f, 0f, 0f);
    }

    private IEnumerator ContinuousFlashSequence(Color color, float duration, float interval)
    {
        Color baseColor = new Color(color.r, color.g, color.b, consistentAlpha);

        while (true)
        {
            // 🔴 Fade in
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(0f, consistentAlpha, t / duration);
                flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                yield return null;
            }

            // 🟢 Fade out
            t = 0f;
            while (t < interval)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(consistentAlpha, 0f, t / interval);
                flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                yield return null;
            }
        }
    }

    private IEnumerator FlashOnceSequence(Color color, float duration, float interval, int count, float fadeOut)
    {
        Color baseColor = new Color(color.r, color.g, color.b, consistentAlpha);

        flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);

        for (int i = 0; i < count; i++)
        {
            flashImage.color = baseColor;
            yield return new WaitForSeconds(duration);

            flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
            yield return new WaitForSeconds(interval);
        }

        float t = 0f;
        while (t < fadeOut)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(consistentAlpha, 0f, t / fadeOut);
            flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            yield return null;
        }

        flashImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
        flashRoutine = null;
    }
}