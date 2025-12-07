using System.Collections;
using UnityEngine;

public class FadeInCanvasGroupStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string contextKey;   // Inspector key to fetch from LevelContext
    [SerializeField] private float fadeDuration = 1f;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        var group = LevelContext.Instance.GetObject<CanvasGroup>(contextKey);

        if (group == null)
        {
            Debug.LogWarning($"FadeInCanvasGroupStep: No CanvasGroup found for key '{contextKey}'");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        // Ensure the group starts hidden and disabled before fading in
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        StartCoroutine(FadeIn(group));
        IsSuccessful = true;
        IsFinished = true;
    }

    private IEnumerator FadeIn(CanvasGroup group)
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            group.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            yield return null;
        }

        group.alpha = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;
    }
}