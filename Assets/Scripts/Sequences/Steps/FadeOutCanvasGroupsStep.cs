using System.Collections;
using UnityEngine;

public class FadeOutCanvasGroupStep : MonoBehaviour, IGameplayStep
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
            Debug.LogWarning($"FadeOutCanvasGroupStep: No CanvasGroup found for key '{contextKey}'");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        StartCoroutine(FadeOut(group));
        IsSuccessful = true;
        IsFinished = true;
    }

    private IEnumerator FadeOut(CanvasGroup group)
    {
        float startAlpha = group.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, 0f, time / fadeDuration);
            yield return null;
        }

        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }
}