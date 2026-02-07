using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
public class WinPanelController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI descriptionLabel;
    [SerializeField] private TextMeshProUGUI rewardLabel;
    [SerializeField] private Image BGImage;
    [SerializeField] private CanvasGroup canvasGroup;       // whole panel
    [SerializeField] private CanvasGroup rewardRoot;        // coins panel root
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float rewardDelay = 0.5f;
    [SerializeField] private float rewardLerpDuration = 1f;

    public void SetWinContent(string description, Sprite background, int levelWonReward)
    {
        if (descriptionLabel != null)
            descriptionLabel.text =  new LocalizedString("UI_Txt" ,description).GetLocalizedString();

        if (BGImage != null)
            BGImage.sprite = background;

        // Reset reward root visibility
        if (rewardRoot != null)
            rewardRoot.alpha = 0f;

        StopAllCoroutines();
        StartCoroutine(ShowWinPanel(levelWonReward));
    }

    private IEnumerator ShowWinPanel(int targetReward)
    {
        // Fade in the whole panel immediately
        yield return StartCoroutine(FadeCanvasGroup(canvasGroup, 0f, 1f, fadeDuration));

        // Wait before showing reward root
        yield return new WaitForSeconds(rewardDelay);

        // Fade in the reward root (coins panel)
        yield return StartCoroutine(FadeCanvasGroup(rewardRoot, 0f, 1f, fadeDuration));

        // Lerp reward number
        yield return StartCoroutine(LerpRewardNumber(0, targetReward, rewardLerpDuration));
    }

    public void FadeOut()
    {
        if (canvasGroup == null) return;
        StopAllCoroutines();
        StartCoroutine(FadeCanvasGroup(canvasGroup, 1f, 0f, fadeDuration));
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float t = 0f;
        cg.alpha = start;
        while (t < duration)
        {
            cg.alpha = Mathf.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        cg.alpha = end;
    }

    private IEnumerator LerpRewardNumber(int startValue, int endValue, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            int currentValue = Mathf.RoundToInt(Mathf.Lerp(startValue, endValue, t / duration));
            rewardLabel.text = currentValue.ToString();
            t += Time.deltaTime;
            yield return null;
        }
        rewardLabel.text = endValue.ToString();
    }
}