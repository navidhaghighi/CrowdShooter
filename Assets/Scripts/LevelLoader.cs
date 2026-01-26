using System.Collections;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    private LevelData currentLevel;
    [SerializeField] private Transform sequenceRoot;

    public void LoadLevel(LevelData level)
    {
        currentLevel = level;
        StartCoroutine(RunSequences());
    }

    public int GetCurrentLevelWinReward()
    {
        if (currentLevel == null)
        {
            Debug.LogWarning("LevelLoader: No current level loaded.");
            return 0; // indicate no level loaded
        }
        return currentLevel.levelWinReward;
    }

    public PlanetType GetCurrentPlanet()
    {
        if (currentLevel == null)
        {
            Debug.LogWarning("LevelLoader: No current level loaded.");
            return PlanetType.Earth; // default fallback
        }
        return currentLevel.planetType;
    }


    private IEnumerator RunSequences()
    {
        yield return null;

        foreach (var prefab in currentLevel.gameplaySequences)
        {
            var seqObj = Instantiate(prefab, sequenceRoot);
            var sequence = seqObj.GetComponent<IGameplaySequence>();

            sequence.Run();

            // Wait until sequence finishes
            yield return new WaitUntil(() => sequence.IsFinished);

            if (!sequence.IsSuccessful)
            {
                RunFailSequence();
                yield break;
            }
        }

        RunWinSequence();
    }

    private void RunFailSequence()
    {
        if (currentLevel.failSequencePrefab)
        {
            var failObj = Instantiate(currentLevel.failSequencePrefab, sequenceRoot);
            var failSeq = failObj.GetComponent<IGameplaySequence>();
            failSeq.Run();

            StartCoroutine(WaitForFailSequence(failSeq));
        }
        else
        {
            Debug.Log("Level failed. No fail sequence prefab assigned.");
            LevelManager.Instance.RestartLevel();
        }
    }

    private void RunWinSequence()
    {
        if (currentLevel.winSequencePrefab)
        {
            var winObj = Instantiate(currentLevel.winSequencePrefab, sequenceRoot);
            var winSeq = winObj.GetComponent<IGameplaySequence>();
            winSeq.Run();

            StartCoroutine(WaitForWinSequence(winSeq));
        }
        else
        {
            Debug.Log("Level complete. No win sequence prefab assigned.");
            LevelManager.Instance.LoadNextLevel();
        }
    }

    private IEnumerator WaitForWinSequence(IGameplaySequence winSeq)
    {
        yield return new WaitUntil(() => winSeq.IsFinished);
        if (winSeq.IsSuccessful)
            LevelManager.Instance.LoadNextLevel();
        else
            LevelManager.Instance.RestartLevel();
    }

    private IEnumerator WaitForFailSequence(IGameplaySequence failSeq)
    {
        yield return new WaitUntil(() => failSeq.IsFinished);
        LevelManager.Instance.RestartLevel();
    }
}
