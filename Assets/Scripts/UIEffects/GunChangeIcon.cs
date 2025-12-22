using System.Collections;
using UnityEngine;

public class GunChangeIcon : MonoBehaviour, IGunChangeReaction
{
    [SerializeField] private GunDatabase gunDatabase;
    [SerializeField] private SpriteRenderer iconRenderer; // assign in inspector

    [Header("Fade Settings")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float visibleDuration = 2f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private Coroutine fadeRoutine;

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        GunData gunData = gunDatabase.GetGun(newGunType);
        if (gunData == null || string.IsNullOrEmpty(gunData.iconPath))
        {
            Debug.LogWarning($"No icon for gun type {newGunType}");
            return;
        }

        Sprite iconSprite = Resources.Load<Sprite>(gunData.iconPath);
        if (iconSprite != null && iconRenderer != null)
        {
            iconRenderer.sprite = iconSprite;
            iconRenderer.gameObject.SetActive(true);

            // Reset alpha to 0 before fading
            Color c = iconRenderer.color;
            c.a = 0f;
            iconRenderer.color = c;

            // Restart fade routine
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(FadeRoutine());
        }
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }

    private IEnumerator FadeRoutine()
    {
        // Fade in
        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / fadeInDuration);
            SetAlpha(alpha);
            yield return null;
        }

        // Hold visible
        yield return new WaitForSeconds(visibleDuration);

        // Fade out
        t = 0f;
        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            float alpha = 1f - Mathf.Clamp01(t / fadeOutDuration);
            SetAlpha(alpha);
            yield return null;
        }

        // Hide completely
        iconRenderer.gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        Color c = iconRenderer.color;
        c.a = alpha;
        iconRenderer.color = c;
    }
}
