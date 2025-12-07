using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class CoinBankLabel : MonoBehaviour, ICoinTotalChangedReaction
{
    [SerializeField] private TextMeshProUGUI coinLabel;           // Assign in Inspector
    [SerializeField] private CanvasGroup labelGroup;   // Assign the parent CanvasGroup
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine fadeCoroutine;

    private void UpdateLabel(int newTotal)
    {
        if (coinLabel != null)
        {
            coinLabel.text = newTotal.ToString();
        }

        if (labelGroup != null)
        {
            // Restart fade-in if already fading
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeInLabel());
        }
    }

    private IEnumerator FadeInLabel()
    {
        labelGroup.alpha = 0f;
        labelGroup.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            labelGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }

        labelGroup.alpha = 1f;
    }

    public void OnCoinTotalChanged(int newTotal)
    {
        UpdateLabel(newTotal);
    }
}
