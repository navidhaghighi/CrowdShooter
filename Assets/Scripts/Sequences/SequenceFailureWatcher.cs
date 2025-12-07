using UnityEngine;

public class SequenceFailureWatcher : MonoBehaviour
{
    [SerializeField] private GenericSequence sequence;
    [SerializeField] private MonoBehaviour[] conditionSources;
    private IFailureCondition[] conditions;

    void Awake()
    {
        conditions = System.Array.ConvertAll(conditionSources, x => x as IFailureCondition);
    }

    void Update()
    {
        if (sequence == null || sequence.IsFinished) return;

        foreach (var cond in conditions)
        {
            if (cond != null && cond.CheckFailure())
            {
                sequence.Fail();
                return;
            }
        }
    }
}