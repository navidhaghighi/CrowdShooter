using UnityEngine;
using System.Collections.Generic;

public class StepRunTracker : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] stepSources; // assign steps in inspector
    private IIdentifiableStep[] identifiableSteps;
    private IGameplayStep[] gameplaySteps;

    private void Awake()
    {
        // Cast arrays once
        identifiableSteps = System.Array.ConvertAll(stepSources, x => x as IIdentifiableStep);
        gameplaySteps = System.Array.ConvertAll(stepSources, x => x as IGameplayStep);
    }

    private void Start()
    {
        InitializeSceneSteps();
    }

    private void InitializeSceneSteps()
    {
        for (int i = 0; i < identifiableSteps.Length; i++)
        {
            var idStep = identifiableSteps[i];
            var gameplayStep = gameplaySteps[i];

            if (idStep == null || gameplayStep == null)
                continue;

            string id = idStep.StepID;

            // Check PlayerPrefs
            if (PlayerPrefs.GetInt(id, 0) == 1)
            {
                gameplayStep.IsFinished = true;
                gameplayStep.IsSuccessful = true;
                Debug.Log($"StepRunTracker: Step {id} already run, marking finished/successful.");
            }
        }
    }

    /// <summary>
    /// Call this when a step successfully completes to persist its run state.
    /// </summary>
    public void MarkRun(IIdentifiableStep step)
    {
        if (step == null) return;
        PlayerPrefs.SetInt(step.StepID, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Reset all stored flags.
    /// </summary>
    public void ResetAll()
    {
        foreach (var idStep in identifiableSteps)
        {
            if (idStep != null)
                PlayerPrefs.DeleteKey(idStep.StepID);
        }
        PlayerPrefs.Save();
    }
}