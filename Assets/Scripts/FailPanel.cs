using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using DG.Tweening;

public class FailPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinLabel;
    [SerializeField] private Image iconImage;
    [SerializeField] private float lerpDuration = 1.0f;
    [SerializeField] private float tickInterval = 0.05f;

    [Header("Buttons")]
    [SerializeField] private Button tripleCoinsButton;   // assign in inspector
    [SerializeField] private Button noThanksButton;      // assign in inspector

    private Coroutine lerpRoutine;
    private float lastTickTime = 0f;

    public void Show(int coinsCollected, Sprite iconSprite)
    {
        gameObject.SetActive(true);

        if (iconImage != null && iconSprite != null)
            iconImage.sprite = iconSprite;

        if (lerpRoutine != null)
            StopCoroutine(lerpRoutine);

        lerpRoutine = StartCoroutine(LerpCoins(coinsCollected));

        // Re-enable buttons when showing panel
        if (tripleCoinsButton != null) tripleCoinsButton.interactable = true;
        if (noThanksButton != null) noThanksButton.interactable = true;

    }

    public void TripleCoins()
    {

        VideoAdManager.Instance.TryShowRewardedAd(
            () => // on reward earned
            {
                if (lerpRoutine != null)
                    StopCoroutine(lerpRoutine);

                int currentCoins = int.Parse(coinLabel.text);
                int tripledCoins = currentCoins * 3;
                CoinBank.Instance.AddCoins(tripledCoins);

                lerpRoutine = StartCoroutine(LerpCoins(tripledCoins));

                // Punch scale effect immediately after tripling
                if (coinLabel != null)
                    coinLabel.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 6, 1f);
            },
            () => // always called when ad closes or fails
            {
                LevelContext.Instance
                    .GetObject<WaitForButtonPressStep>(ContextObjectKeys.continueButtonKey)
                    .ButtonPressed();

                DisableButtons();
            }, true
        );

    }

    public void NoThanks()
    {
        //disabled ads for now because they are too intrusive and users are uninstalling.

        VideoAdManager.Instance.TryShowInterstitialAd(
            () =>
            {
                LevelContext.Instance
                    .GetObject<WaitForButtonPressStep>(ContextObjectKeys.continueButtonKey)
                    .ButtonPressed();

                DisableButtons();
            }
        );

    }

    private void DisableButtons()
    {
        if (tripleCoinsButton != null) tripleCoinsButton.interactable = false;
        if (noThanksButton != null) noThanksButton.interactable = false;
    }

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
        int lastDisplayedCoins = startCoins;

        while (elapsed < lerpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / lerpDuration);
            int currentCoins = Mathf.RoundToInt(Mathf.Lerp(startCoins, targetCoins, t));

            if (coinLabel != null)
                coinLabel.text = $"{currentCoins}";

            if (currentCoins != lastDisplayedCoins && Time.time - lastTickTime >= tickInterval)
            {
                SoundManager.Instance.PlaySound("coin_tick", transform.position);
                lastDisplayedCoins = currentCoins;
                lastTickTime = Time.time;
            }

            yield return null;
        }

        if (coinLabel != null)
            coinLabel.text = $"{targetCoins}";

        yield return new WaitForSeconds(0.3f);

        if (coinLabel != null)
            coinLabel.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 8, 1f);

        SoundManager.Instance.PlaySound("coin_finish", transform.position);
    }
}