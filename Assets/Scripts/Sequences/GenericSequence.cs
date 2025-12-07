using System.Collections;
using UnityEngine;

public class GenericSequence : MonoBehaviour, IGameplaySequence
{
    [SerializeField] private MonoBehaviour[] stepSources; // assign step prefabs/components
    private IGameplayStep[] steps;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private void Awake()
    {
        steps = System.Array.ConvertAll(stepSources, x => x as IGameplayStep);
    }

    public virtual void Run()
    {
        StartCoroutine(RunSteps());
    }

    private IEnumerator RunSteps()
    {
        foreach (var step in steps)
        {
            step.Reset();
            step.Run();

            // Wait until step finishes
            yield return new WaitUntil(() => step.IsFinished);

            if (!step.IsSuccessful)
            {
                // Fail fast
                Fail();
                yield break;
            }
        }

        // All steps succeeded
        Success();
    }

    public virtual void Success()
    {
        IsSuccessful = true;
        IsFinished = true;
    }

    public virtual void Fail()
    {
        IsSuccessful = false;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        foreach (var step in steps)
            step?.Reset();
    }
}
