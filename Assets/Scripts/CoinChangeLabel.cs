using UnityEngine;
using TMPro;
using DG.Tweening;
using RTLTMPro; // for fade animations

public class CoinChangeLabel : MonoBehaviour, ICoinTotalChangedReaction
{
    [Header("UI References")]
    [SerializeField] private RTLTextMeshPro coinChangeLabel;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float visibleDuration = 2f;

    private int lastTotalCoins = 0;
    private bool initialized = false;

    private void Awake()
    {
        if (coinChangeLabel != null)
        {
            coinChangeLabel.text = "";
            coinChangeLabel.alpha = 0f;
        }
    }

    public void OnCoinTotalChanged(int newTotal)
    {
        if (coinChangeLabel == null) return;

        int delta = newTotal - lastTotalCoins;
        lastTotalCoins = newTotal;

        // First call is initialization: skip showing label
        if (!initialized)
        {
            initialized = true;
            return;
        }

        if (delta == 0) return;

        // Set text and color
        if (delta > 0)
        {
            coinChangeLabel.text = $"+{delta}";
            coinChangeLabel.color = Color.green;
        }
        else
        {
            coinChangeLabel.text = $"{delta}";
            coinChangeLabel.color = Color.red;
        }

        // Kill any existing tweens
        coinChangeLabel.DOKill();

        // Reset alpha
        coinChangeLabel.alpha = 0f;

        // Fade in, wait, then fade out
        coinChangeLabel.DOFade(1f, fadeDuration)
            .OnComplete(() =>
            {
                coinChangeLabel.DOFade(0f, fadeDuration)
                    .SetDelay(visibleDuration);
            });
    }
}