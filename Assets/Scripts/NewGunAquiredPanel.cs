using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class NewGunAcquiredPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Glow Settings")]
    [SerializeField] private Transform glowObject;
    [SerializeField] private float glowScaleMin = 0.9f;
    [SerializeField] private float glowScaleMax = 1.1f;
    [SerializeField] private float glowSpeed = 2f;

    [Header("Gun UI References")]
    [SerializeField] private Image gunIcon;
    [SerializeField] private TextMeshProUGUI gunNameText;
    [SerializeField] private RectTransform gunIconRect;

    [Header("Gun List")]
    [SerializeField] private List<GunInfo> guns = new List<GunInfo>();

    private Coroutine fadeRoutine;
    private Coroutine glowRoutine;

    private void Awake()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (glowObject != null)
        {
            glowObject.localScale = Vector3.one * glowScaleMin;
        }
    }

    /// <summary>
    /// Show the panel for a specific gun type.
    /// </summary>
    public void ShowPanel(GunController.GunType gunType)
    {
        GunInfo info = guns.Find(g => g.gunType == gunType);
        if (info != null)
        {
            if (gunIcon != null)
            {
                gunIcon.sprite = info.icon;
                gunIconRect.sizeDelta = new Vector2(info.width, info.height);
            }

            if (gunNameText != null)
                gunNameText.text = info.gunName + " Equipped!";
        }
        else
        {
            Debug.LogWarning($"No GunInfo found for {gunType}");
        }

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        if (glowRoutine != null) StopCoroutine(glowRoutine);

        fadeRoutine = StartCoroutine(ShowAndAutoHide());
        Debug.Log($"New gun acquired panel shown for {gunType}");
    }

    public void HidePanel()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        if (glowRoutine != null) StopCoroutine(glowRoutine);

        fadeRoutine = StartCoroutine(FadeCanvasGroup(0f));
    }

    private IEnumerator ShowAndAutoHide()
    {
        yield return FadeCanvasGroup(1f);

        if (glowObject != null)
            glowRoutine = StartCoroutine(PingPongGlow());

        yield return new WaitForSeconds(2f);

        yield return FadeCanvasGroup(0f);

        if (glowRoutine != null)
        {
            StopCoroutine(glowRoutine);
            glowRoutine = null;
        }
    }

    private IEnumerator FadeCanvasGroup(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        canvasGroup.interactable = targetAlpha > 0.9f;
        canvasGroup.blocksRaycasts = targetAlpha > 0.9f;
    }

    private IEnumerator PingPongGlow()
    {
        while (true)
        {
            float scale = Mathf.Lerp(glowScaleMin, glowScaleMax, Mathf.PingPong(Time.time * glowSpeed, 1f));
            glowObject.localScale = Vector3.one * scale;
            yield return null;
        }
    }
}

[System.Serializable]
public class GunInfo
{
    public GunController.GunType gunType;
    public Sprite icon;
    public string gunName;
    public float width;
    public float height;
}