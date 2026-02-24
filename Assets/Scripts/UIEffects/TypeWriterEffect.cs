using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;    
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
    private void Start()
    {
        label.isRightToLeftText = false; // for English
        label.isRightToLeftText = true;  // for Persian/Arabic
    }

    public void ShowMessage(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = CoroutineManager.Instance. StartCoroutine(TypewriterRoutine(message));
    }

    private IEnumerator TypewriterRoutine(string key)
    {
        // Resolve localized text
        string localizedText = new LocalizedString("UI_Txt", key).GetLocalizedString();
        label.isRightToLeftText = LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("fa")
                              || LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("ar");

        label.text = localizedText;
        label.maxVisibleCharacters = 0;
        canvasGroup.alpha = 1f;

        // Typewriter effect
        for (int i = 0; i <= localizedText.Length; i++)
        {
            label.maxVisibleCharacters = i;
            label.ForceMeshUpdate();
            yield return new WaitForSeconds(typeDelay);
        }

        // Keep text visible for displayDuration
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        // Ensure fully hidden
        canvasGroup.alpha = 0f;
    }
}