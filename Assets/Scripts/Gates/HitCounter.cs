using System.Linq;
using UnityEngine;

public class HitCounterBehavior : GateBehaviorBase
{
    private bool initialized = false;
    [SerializeField] private bool activateOnComplete = false;
    [SerializeField] private bool fixedCounting; // when true, only holds the initial value and does not change
    [SerializeField] private bool isPositiveGate = true;

    [Header("Throttling Settings")]
    [SerializeField] private float hitCooldown = 0.2f; // seconds between accepted hits
    [SerializeField] private int maxHitsPerFrame = 1;  // optional clamp

    private float lastHitTime = -999f;
    private int hitsThisFrame = 0;
    private int lastFrameCount = -1;

    [SerializeField] private MonoBehaviour[] gateEventReactionSources;
    private IGateValueReaction[] gateValueReactions;

    [SerializeField] private MonoBehaviour[] gateMaxReachedReactionSources;
    private IGateMaxReachedReaction[] gateMaxReachedReactions;

    [SerializeField] private MonoBehaviour[] hitCounterInitializedReactionSources;
    private IGateHitCounterInitialized[] hitCounterInitializedReactions;

    // Live counter
    private int requiredHits;

    // Remember initial configuration
    private int initialRequiredHits;
    private bool countUpAfterZero;   // if the initial value was negative, we will count upwards after crossing zero
    private bool hasCrossedZero;     // once we cross zero, we switch to upward counting (if applicable)

    // Maximum cap from InlineHitCounterGate
    private int maximumNumber = 0;

    public int InitialHits => initialRequiredHits;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is InlineHitCounterGate counter)
        {
            requiredHits = counter.startHits;
            initialRequiredHits = requiredHits;
            countUpAfterZero = initialRequiredHits < 0;
            maximumNumber = counter.maxmimumNumber;

        }
        else if (info is InlineObstaclesGate obstacleInfo)
        {
            requiredHits = obstacleInfo.baseRequiredHits;
            initialRequiredHits = requiredHits;
            countUpAfterZero = false;
            maximumNumber = int.MaxValue;
        }
        else if (info is ExpandingGateEffect expandingInfo)
        {
            requiredHits = isPositiveGate ? expandingInfo.positiveSoldiers : expandingInfo.negativeSoldiers;
            initialRequiredHits = requiredHits;
            countUpAfterZero = initialRequiredHits < 0;
            maximumNumber = int.MaxValue;
        }
        else return;

        gateValueReactions = (gateEventReactionSources != null && gateEventReactionSources.Length > 0)
            ? System.Array.ConvertAll(gateEventReactionSources, x => x as IGateValueReaction)
            : System.Array.Empty<IGateValueReaction>();

        gateMaxReachedReactions = (gateMaxReachedReactionSources != null && gateMaxReachedReactionSources.Length > 0)
            ? System.Array.ConvertAll(gateMaxReachedReactionSources, x => x as IGateMaxReachedReaction)
            : System.Array.Empty<IGateMaxReachedReaction>();

        hitCounterInitializedReactions = (hitCounterInitializedReactionSources != null && hitCounterInitializedReactionSources.Length > 0)
            ? System.Array.ConvertAll(hitCounterInitializedReactionSources, x => x as IGateHitCounterInitialized)
            : System.Array.Empty<IGateHitCounterInitialized>();

        foreach (var item in hitCounterInitializedReactions)
        {
            item?.HitCounterInitialized(requiredHits, maximumNumber);
        }
        if (maximumNumber <= 0)
            maximumNumber = requiredHits;
        initialized = true;
        NotifyValueChanged();
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (fixedCounting)
            return;

        // --- Throttling guard ---
        if (Time.time - lastHitTime < hitCooldown)
            return;

        if (Time.frameCount == lastFrameCount)
        {
            hitsThisFrame++;
            if (hitsThisFrame > maxHitsPerFrame)
                return;
        }
        else
        {
            lastFrameCount = Time.frameCount;
            hitsThisFrame = 1;
        }

        lastHitTime = Time.time;

        // --- Logic with cap ---
        if (!hasCrossedZero)
        {
            if (requiredHits > 0)
            {
                requiredHits -= amount;
                if (requiredHits <= 0)
                {
                    requiredHits = 0;
                    hasCrossedZero = countUpAfterZero;
                }
            }
            else if (requiredHits < 0)
            {
                int newVal = requiredHits + amount;
                if (newVal >= 0)
                {
                    hasCrossedZero = true;
                    requiredHits = countUpAfterZero ? newVal : 0;
                }
                else
                {
                    requiredHits = newVal;
                }
            }
            else
            {
                if (countUpAfterZero)
                {
                    IncrementWithClamp(amount);
                }
                else
                {
                    requiredHits = Mathf.Max(0, requiredHits - amount);
                }
            }
        }
        else
        {
            if (countUpAfterZero)
            {
                IncrementWithClamp(amount);
            }
            else
            {
                requiredHits = Mathf.Max(0, requiredHits - amount);
            }
        }

        NotifyValueChanged();
    }

    private void IncrementWithClamp(int amount)
    {
        requiredHits += amount;
        if (requiredHits >= maximumNumber)
        {
            requiredHits = maximumNumber;
            NotifyMaxReached();
        }
    }

    public int CurrentCount => requiredHits;

    private void NotifyValueChanged()
    {
        foreach (var r in gateValueReactions)
        {
            if (r == null) continue;

            int clampedValue = Mathf.Min(requiredHits, maximumNumber);

            if (clampedValue == 0 && (!countUpAfterZero || !hasCrossedZero))
            {
                r.OnGateValueChanged(0);
            }
            else
            {
                r.OnGateValueChanged(clampedValue);
            }
        }
    }

    private void NotifyMaxReached()
    {
        foreach (var r in gateMaxReachedReactions)
        {
            r?.OnGateMaxReached(maximumNumber);
        }
    }
}