using UnityEngine;

public class HitCounterBehavior : GateBehaviorBase
{
    [SerializeField] private bool activateOnComplete = false;


    [SerializeField] private MonoBehaviour[] gateEventReactionSources;
    private IGateValueReaction[] gateValueReactions;

    // Live counter
    private int requiredHits;

    // Remember initial configuration
    private int initialRequiredHits;
    private bool countUpAfterZero;   // if the initial value was negative, we will count upwards after crossing zero
    private bool hasCrossedZero;     // once we cross zero, we switch to upward counting (if applicable)

    public int InitialHits => initialRequiredHits;

    protected override void HandleInfo(GateEffectInfo info)
    {
        if (info is HitCounterInfo counter)
        {
            requiredHits = counter.startHits;
            initialRequiredHits = requiredHits;
            countUpAfterZero = initialRequiredHits < 0;
        }
        else if (info is ObstaclesGateInfo obstacleInfo)
        {
            requiredHits = obstacleInfo.requiredHits; // dynamic value passed in
            initialRequiredHits = requiredHits;
            countUpAfterZero = false; // obstacles always count down
        }

        gateValueReactions = (gateEventReactionSources != null && gateEventReactionSources.Length > 0)
            ? System.Array.ConvertAll(gateEventReactionSources, x => x as IGateValueReaction)
            : System.Array.Empty<IGateValueReaction>();

        NotifyValueChanged();
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        // Phase A: before crossing zero
        if (!hasCrossedZero)
        {
            if (requiredHits > 0)
            {
                // Positive requirement: count down toward zero
                requiredHits -= amount;

                if (requiredHits <= 0)
                {
                    requiredHits = 0;
                    hasCrossedZero = countUpAfterZero; // only switch modes if initial was negative

                    // Optional activation on completion of the "down" phase
                    //if (activateOnComplete) gate.ActivateGate();
                }
            }
            else if (requiredHits < 0)
            {
                // Negative requirement: count up toward zero
                int newVal = requiredHits + amount;

                if (newVal >= 0)
                {
                    // Crossed zero; if initial was negative, start counting upwards with carryover
                    hasCrossedZero = true;
                    requiredHits = countUpAfterZero ? newVal : 0;

                    //if (activateOnComplete) gate.ActivateGate();
                }
                else
                {
                    requiredHits = newVal;
                }
            }
            else // requiredHits == 0 before hit
            {
                // If starting at zero and the initial was negative, we immediately begin counting up
                if (countUpAfterZero)
                {
                    hasCrossedZero = true;
                    requiredHits += amount; // begin upward counting
                }
                // else: remain at zero
            }
        }
        // Phase B: after crossing zero (only if initial was negative)
        else
        {
            if (countUpAfterZero)
            {
                // Now we count upwards: each hit increases the value
                requiredHits += amount;
            }
            else
            {
                // Safety: if we somehow landed here without count-up mode, clamp at zero
                requiredHits = Mathf.Max(0, requiredHits - amount);
            }
        }

        NotifyValueChanged();
    }

    // Expose current counter for other behaviors to read
    public int CurrentCount => requiredHits;

    // --- Helpers ---
    private void NotifyValueChanged()
    {

        if (gateValueReactions != null)
        {
            for (int i = 0; i < gateValueReactions.Length; i++)
            {
                var r = gateValueReactions[i];
                if (r != null) r.OnGateValueChanged(requiredHits);
            }
        }
    }
}
