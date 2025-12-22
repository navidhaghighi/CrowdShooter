using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A composite gameplay step that succeeds if ANY of its child steps succeed.
/// </summary>
public class AnyStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private List<MonoBehaviour> stepComponents; // assign in inspector
    private List<IGameplayStep> steps = new();

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get;  set; }

    private void Awake()
    {
        steps.Clear();
        foreach (var comp in stepComponents)
        {
            if (comp is IGameplayStep step)
                steps.Add(step);
            else
                Debug.LogError($"AnyStep: {comp.name} does not implement IGameplayStep");
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;

        foreach (var step in steps)
            step?.Reset();
    }

    public void Run()
    {
        Reset();

        foreach (var step in steps)
            step?.Run();

        StartCoroutine(CheckCompletion());
    }

    private IEnumerator CheckCompletion()
    {
        while (!IsFinished)
        {
            foreach (var step in steps)
            {
                if (step != null && step.IsFinished && step.IsSuccessful)
                {
                    IsFinished = true;
                    IsSuccessful = true;
                    yield break;
                }
            }

            yield return null;
        }
    }
}