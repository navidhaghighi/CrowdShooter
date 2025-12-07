using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    public Image flashImage;                // Assign your full-screen UI Image
    public Color flashColor = new Color(1f, 1f, 1f, 0.5f); // Example: semi-transparent white
    public float flashDuration = 0.2f;      // How long each flash stays visible
    public float flashInterval = 0.2f;      // Time between flashes
    public int flashCount = 3;              // How many flashes before fade out
    public float fadeOutDuration = 0.5f;    // Fade out time after last flash

    private Coroutine flashRoutine;

    public void StartFlash()
    {
        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashSequence());
    }

    private IEnumerator FlashSequence()
    {
        // Start fully transparent
        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);

        for (int i = 0; i < flashCount; i++)
        {
            // Flash on (use flashColor alpha)
            flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, flashColor.a);
            yield return new WaitForSeconds(flashDuration);

            // Flash off
            flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
            yield return new WaitForSeconds(flashInterval);
        }

        // Fade out smoothly from flashColor.a → 0
        float t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(flashColor.a, 0f, t / fadeOutDuration);
            flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, alpha);
            yield return null;
        }

        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
        flashRoutine = null;
    }
}