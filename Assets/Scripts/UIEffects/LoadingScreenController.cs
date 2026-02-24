using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LoadingScreenController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform starBackground;   // assign your starry BG image
    [SerializeField] private TextMeshProUGUI loadingLabel;   // assign TMP text
    [SerializeField] private CanvasGroup labelCanvasGroup;   // 🔥 CanvasGroup on the label itself
    [SerializeField] private CanvasGroup rootCanvasGroup;    // optional: CanvasGroup on the root

    [Header("Parallax Settings")]
    [SerializeField] private float parallaxAmplitude = 30f;  // max pixels left/right
    [SerializeField] private float parallaxSpeed = 0.5f;     // oscillation speed

    [Header("Typewriter Settings")]
    [SerializeField] private float typeDelay = 0.05f;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float totalLifetime = 5f;       // how long before fade+deactivate

    private Coroutine currentRoutine;
    private Vector2 startPos;

    void Awake()
    {
        if (labelCanvasGroup != null)
            labelCanvasGroup.alpha = 0f;

        if (rootCanvasGroup != null)
            rootCanvasGroup.alpha = 1f; // keep root visible

        if (starBackground != null)
            startPos = starBackground.anchoredPosition;
    }

    void Start()
    {
        ShowMessage("loading");
    }

    void Update()
    {
        // Oscillating parallax background (ping-pong style)
        if (starBackground != null)
        {
            float offsetX = Mathf.Sin(Time.time * parallaxSpeed) * parallaxAmplitude;
            starBackground.anchoredPosition = startPos + new Vector2(offsetX, 0f);
        }
    }

    public void ShowMessage(string key)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(TypewriterRoutine(key));
    }

    private IEnumerator TypewriterRoutine(string key)
    {
        // Resolve localized text asynchronously
        var localizedString = new LocalizedString("UI_Txt", key);
        var operation = localizedString.GetLocalizedStringAsync();
        yield return operation;

        string localizedText = operation.Result;

        // Handle RTL languages
        loadingLabel.isRightToLeftText = LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("fa")
                                      || LocalizationSettings.SelectedLocale.Identifier.Code.StartsWith("ar");

        loadingLabel.text = localizedText;
        loadingLabel.maxVisibleCharacters = 0;

        // 🔥 Fade in the label itself
        labelCanvasGroup.alpha = 1f;

        // Typewriter effect
        for (int i = 0; i <= localizedText.Length; i++)
        {
            loadingLabel.maxVisibleCharacters = i;
            loadingLabel.ForceMeshUpdate();
            yield return new WaitForSeconds(typeDelay);
        }

        // Keep text visible until lifetime expires
        yield return new WaitForSeconds(totalLifetime);

        // Fade out the label
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            labelCanvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        labelCanvasGroup.alpha = 0f;

        // Deactivate the whole loading screen object
        gameObject.SetActive(false);
    }
}