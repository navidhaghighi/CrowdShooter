using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI objectiveLabel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;   // seconds to fade in/out
    [SerializeField] private float displayDuration = 2.5f; // how long to stay visible

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f; // start hidden
    }

    public void ShowObjective(string message)
    {
        if (objectiveLabel == null || canvasGroup == null)
        {
            Debug.LogWarning("[ObjectiveManager] Missing references.");
            return;
        }

        objectiveLabel.text = new LocalizedString( "UI_Txt",message).GetLocalizedString();

        // Stop any ongoing fade sequence
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // Fade in
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Wait while visible
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        t = 0f;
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