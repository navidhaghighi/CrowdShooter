using UnityEngine;
using TMPro;
using System.Collections;

public class Typewriter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float typeDelay = 0.05f;     // delay between characters
    [SerializeField] private float displayDuration = 2f;  // how long text stays after typing
    [SerializeField] private float fadeDuration = 0.5f;   // fade out duration

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f; // start hidden
    }

    public void ShowMessage(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(TypewriterRoutine(message));
    }

    private IEnumerator TypewriterRoutine(string message)
    {
        // Reset
        label.text = "";
        canvasGroup.alpha = 1f;

        // Type characters one by one
        foreach (char c in message)
        {
            label.text += c;
            yield return new WaitForSeconds(typeDelay);
        }

        // Wait while fully visible
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        currentRoutine = null;
    }
}