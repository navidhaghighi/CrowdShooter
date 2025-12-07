using UnityEngine;
using System.Collections;

public class MenuUIController : MonoBehaviour, ILevelEvents
{
    [Header("UI Groups to Fade")]
    [SerializeField] private CanvasGroup[] canvasGroups;
    [SerializeField] private float fadeDuration = 1f;

    public void OnLevelFailed(LevelData level)
    {
        throw new System.NotImplementedException();
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnLevelWon(LevelData level)
    {
    }

    public void OnStartSequenceBegan()
    {
        // ✅ Start fading out all canvas groups
        foreach (var group in canvasGroups)
        {
            if (group != null)
                StartCoroutine(FadeOut(group));
        }
    }

    public void OnStartSequenceEnded()
    {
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
