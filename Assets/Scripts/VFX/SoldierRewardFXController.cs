using TMPro;
using System.Collections;
using UnityEngine;

public class SoldierRewardFXController : MonoBehaviour, IGateValueReaction
{
    [SerializeField] private TextMeshPro floatingText;
    [SerializeField] private GameObject[] ghostSoldiers;
    [SerializeField] private int rewardAmount = 3;

    private bool hasTriggered = false;

    public void OnGateValueChanged(int value)
    {
        if (hasTriggered || value > 0) return;

        gameObject.SetActive(true);
        hasTriggered = true;
        Play(rewardAmount);
    }

    [ContextMenu("TestPlay")]
    public void TestPlay()
    {
        hasTriggered = false;
        OnGateValueChanged(0);
    }

    public void Play(int count)
    {
        if (floatingText != null)
            floatingText.text = $"+{count} SOLDIERS";

        foreach (var ghost in ghostSoldiers)
        {
            if (ghost != null)
                ghost.SetActive(true);
        }

        // Start punch + grow animation
        StartCoroutine(AnimateFX());

        // Auto-cleanup
        StartCoroutine(DestroyDelayed());
    }

    private IEnumerator AnimateFX()
    {
        Transform fxRoot = transform;
        Vector3 originalScale = fxRoot.localScale;

        // Punch scale (overshoot)
        float punchDuration = 0.2f;
        float punchFactor = 1.3f;
        float t = 0f;
        while (t < punchDuration)
        {
            t += Time.deltaTime;
            float progress = t / punchDuration;
            float scale = Mathf.Lerp(1f, punchFactor, progress);
            fxRoot.localScale = originalScale * scale;
            yield return null;
        }

        // Return to normal
        fxRoot.localScale = originalScale;

        // Slowly grow over time
        float growDuration = 1.5f;
        t = 0f;
        while (t < growDuration)
        {
            t += Time.deltaTime;
            float progress = t / growDuration;
            float scale = Mathf.Lerp(1f, 1.2f, progress); // grow to 120%
            fxRoot.localScale = originalScale * scale;
            yield return null;
        }
    }

    private IEnumerator DestroyDelayed()
    {
        // Fade out text and ghosts before disabling
        yield return new WaitForSeconds(1.5f);

        if (floatingText != null)
        {
            float fadeDuration = 0.5f;
            float t = 0f;
            Color startColor = floatingText.color;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
                floatingText.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
    }
}
