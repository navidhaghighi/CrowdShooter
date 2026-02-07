using RTLTMPro;
using System.Collections;
using TMPro;
using UnityEngine;

public class SoldierCountLabel : MonoBehaviour, ISoldierCountChangedReaction
{
    [SerializeField] private RTLTextMeshPro totalSoldiersLabel;
    [SerializeField] private RTLTextMeshPro soldierDifferenceLabel;

    [Header("Flash Settings")]
    [SerializeField] private Color gainTint = Color.green;
    [SerializeField] private Color lossTint = Color.red;
    [SerializeField] private float flashDuration = 0.5f;
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine totalFlashRoutine;
    private Coroutine diffFlashRoutine;

    // Cache the true base color of the total soldiers label
    private Color baseTotalColor;

    private void Awake()
    {
        if (totalSoldiersLabel != null)
            baseTotalColor = totalSoldiersLabel.color;

        if (soldierDifferenceLabel != null)
        {
            Color c = soldierDifferenceLabel.color;
            c.a = 0f; // start hidden
            soldierDifferenceLabel.color = c;
        }
    }

    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        // Always update the total count
        totalSoldiersLabel.text = newCount.ToString();

        // If silent, skip flashing and difference label
        if (silent)
        {
            // Ensure difference label stays hidden
            if (soldierDifferenceLabel != null)
            {
                Color c = soldierDifferenceLabel.color;
                c.a = 0f;
                soldierDifferenceLabel.color = c;
            }

            // Stop any running coroutines
            if (totalFlashRoutine != null) StopCoroutine(totalFlashRoutine);
            if (diffFlashRoutine != null) StopCoroutine(diffFlashRoutine);

            return;
        }

        // Only show difference if there was an actual change
        if (delta != 0)
        {
            soldierDifferenceLabel.text = delta > 0 ? "+" + delta.ToString() : delta.ToString();

            if (totalFlashRoutine != null) StopCoroutine(totalFlashRoutine);
            totalFlashRoutine = StartCoroutine(FlashLabel(totalSoldiersLabel, delta));

            if (diffFlashRoutine != null) StopCoroutine(diffFlashRoutine);
            diffFlashRoutine = StartCoroutine(FlashAndFadeDifferenceLabel(delta));
        }
        else
        {
            // Ensure difference label stays hidden when no change
            Color c = soldierDifferenceLabel.color;
            c.a = 0f;
            soldierDifferenceLabel.color = c;
        }
    }

    private IEnumerator FlashLabel(TextMeshProUGUI label, int delta)
    {
        Color flashColor = delta > 0 ? gainTint : lossTint;
        flashColor.a = baseTotalColor.a; // preserve alpha

        label.color = flashColor;
        yield return new WaitForSeconds(flashDuration);

        // Always restore to the cached base color
        label.color = baseTotalColor;
    }

    private IEnumerator FlashAndFadeDifferenceLabel(int delta)
    {
        Color baseColor = delta > 0 ? gainTint : lossTint;
        baseColor.a = 0f;
        soldierDifferenceLabel.color = baseColor;

        // Fade in
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            Color c = baseColor;
            c.a = alpha;
            soldierDifferenceLabel.color = c;
            yield return null;
        }

        // Hold visible for flashDuration
        yield return new WaitForSeconds(flashDuration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            Color c = baseColor;
            c.a = alpha;
            soldierDifferenceLabel.color = c;
            yield return null;
        }

        // Ensure fully hidden at the end
        Color final = soldierDifferenceLabel.color;
        final.a = 0f;
        soldierDifferenceLabel.color = final;
    }
}