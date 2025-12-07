using System.Collections;
using TMPro;
using UnityEngine;

public class ExplosionUIBadge : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI barrelLabel;
    [SerializeField] private TextMeshProUGUI killLabel;
    [SerializeField] private TextMeshProUGUI soldierLabel;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float visibleDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private ExplosionUIBadgePool pool; // back‑reference

    public void Initialize(ExplosionUIBadgePool poolRef)
    {
        pool = poolRef;
    }

    public void Setup(ExplosionFeedbackData data)
    {
        barrelLabel.text = $"×{data.sourceBarrelCount}";
        killLabel.text = $"×{data.enemiesKilled}";
        soldierLabel.text = $"+{data.soldiersGained}";

        canvasGroup.alpha = 0f;
        gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        // Fade In
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeInDuration);
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Stay visible
        yield return new WaitForSeconds(visibleDuration);

        // Fade Out
        t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeOutDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;

        gameObject.SetActive(false);

        // ✅ Tell pool this badge is free again
        if (pool != null)
            pool.RecycleBadge(this);
    }
    public void ForceFadeOut()
    {
        StopAllCoroutines();
        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);

        // notify pool if needed
        if (pool != null)
            pool.RecycleBadge(this);
    }

}
