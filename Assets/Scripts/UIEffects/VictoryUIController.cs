using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class VictoryUIController : MonoBehaviour,ICoinsEarnedReaction
{
    public static VictoryUIController Instance;
    public GameObject victoryPanel;
    [Header("UI References")]
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI victoryLabel;

    [Header("Animation Settings")]
    public float coinLerpDuration = 2f;
    public float labelBounceScale = 1.3f;
    public float labelBounceDuration = 0.5f;

    void Awake() => Instance = this;

    public void ShowReward(int coinsEarned)
    {
        victoryPanel.SetActive(true);
        StartCoroutine(LerpCoins(0, coinsEarned, coinLerpDuration));
        StartCoroutine(BounceVictoryLabel());
    }

    private IEnumerator LerpCoins(int startValue, int endValue, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int currentValue = Mathf.RoundToInt(Mathf.Lerp(startValue, endValue, t));
            coinText.text = currentValue.ToString();
            yield return null;
        }
        coinText.text = endValue.ToString();
    }

    private IEnumerator BounceVictoryLabel()
    {
        Vector3 originalScale = victoryLabel.transform.localScale;
        Vector3 targetScale = originalScale * labelBounceScale;

        float elapsed = 0f;
        while (elapsed < labelBounceDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / labelBounceDuration;
            float scaleFactor = Mathf.Sin(t * Mathf.PI);
            victoryLabel.transform.localScale = Vector3.Lerp(originalScale, targetScale, scaleFactor);
            yield return null;
        }
        victoryLabel.transform.localScale = originalScale;
    }

    public void OnCoinsEarned(int amount)
    {
        ShowReward(amount);
    }
}
