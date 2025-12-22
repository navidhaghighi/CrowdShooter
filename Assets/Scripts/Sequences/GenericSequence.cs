using System.Collections;
using UnityEngine;

public class GenericSequence : MonoBehaviour, IGameplaySequence
{
    [SerializeField] private MonoBehaviour[] stepSources; // assign step prefabs/components
    private IGameplayStep[] steps;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }
    [SerializeField]
    private StepRunTracker stepTracker;
    [SerializeField]
    private bool disableOnSuccess = true;

    [SerializeField]
    private bool disableOnFail = true;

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
            if(step.IsFinished||step.IsSuccessful)
                continue;
            step.Reset();
            step.Run();

            yield return new WaitUntil(() => step.IsFinished);

            if (!step.IsSuccessful)
            {
                Fail();
                yield break;
            }

            // ✅ Mark run if step is identifiable
            if (step is IIdentifiableStep identifiable)
            {
                if (stepTracker != null)
                    stepTracker.MarkRun(identifiable);
            }
        }

        Success();
    }

    public virtual void Success()
    {
        IsSuccessful = true;
        IsFinished = true;
        if(disableOnSuccess)
            gameObject.SetActive(false);
    }

    public virtual void Fail()
    {
        IsSuccessful = false;
        IsFinished = true;
        if (disableOnFail)
            gameObject.SetActive(false);
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        foreach (var step in steps)
            step?.Reset();
    }
}
