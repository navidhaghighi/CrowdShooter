using UnityEngine;
using TMPro;
using System.Collections;

public class SoldierHerdLabelController : MonoBehaviour, ISoldierCountChangedReaction
{
    [SerializeField] private TextMeshProUGUI countLabel;
    [SerializeField] private Transform labelBackgroundRoot;
    [SerializeField] private float yOffset = 0.1f;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float visibleDuration = 1.5f; // how long to stay visible before fading out

    private Coroutine fadeRoutine;

    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        if (countLabel == null || labelBackgroundRoot == null) return;

        // Always update the text value
        countLabel.text = newCount.ToString();

        // If silent, don't show or flash the label
        if (silent==false)
        {
            // Ensure label is hidden immediately
            CanvasGroup group = labelBackgroundRoot.GetComponent<CanvasGroup>();
            if (group == null)
                group = labelBackgroundRoot.gameObject.AddComponent<CanvasGroup>();

            group.alpha = 0f;

            // Stop any running fade routines
            if (fadeRoutine != null)
            {
                StopCoroutine(fadeRoutine);
                fadeRoutine = null;
            }

            return;
        }

        // Position label above herd center (fallback: herd root)
        Vector3 herdCenter = transform.position;
        labelBackgroundRoot.position = new Vector3(herdCenter.x, herdCenter.y + yOffset, herdCenter.z);
        labelBackgroundRoot.rotation = Camera.main.transform.rotation;

        // Restart fade sequence
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        CanvasGroup group = labelBackgroundRoot.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = labelBackgroundRoot.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
        }

        // Fade in
        float t = 0f;
        while (t < fadeDuration)
        {
            group.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        group.alpha = 1f;

        // Stay visible for a while
        yield return new WaitForSeconds(visibleDuration);

        // Fade out
        t = 0f;
        while (t < fadeDuration)
        {
            group.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        group.alpha = 0f;
    }
}