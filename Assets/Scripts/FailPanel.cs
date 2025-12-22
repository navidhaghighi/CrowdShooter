using UnityEngine;
using TMPro;
using System.Collections;

public class FailPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinLabel;
    [SerializeField] private float lerpDuration = 1.0f;

    private Coroutine lerpRoutine;

    /// <summary>
    /// Show the panel and animate the coin count.
    /// </summary>
    public void Show(int coinsCollected)
    {
        gameObject.SetActive(true);

        if (lerpRoutine != null)
            StopCoroutine(lerpRoutine);

        lerpRoutine = StartCoroutine(LerpCoins(coinsCollected));
    }

    /// <summary>
    /// Hide the panel.
    /// </summary>
    public void Hide()
    {
        if (lerpRoutine != null)
        {
            StopCoroutine(lerpRoutine);
            lerpRoutine = null;
        }

        gameObject.SetActive(false);
    }

    private IEnumerator LerpCoins(int targetCoins)
    {
        float elapsed = 0f;
        int startCoins = 0;

        while (elapsed < lerpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / lerpDuration);
            int currentCoins = Mathf.RoundToInt(Mathf.Lerp(startCoins, targetCoins, t));

            if (coinLabel != null)
                coinLabel.text = $"{currentCoins}";

            yield return null;
        }

        // Ensure final value
        if (coinLabel != null)
            coinLabel.text = $"{targetCoins}";
    }
}