using UnityEngine;


// Optional: shared base to reduce duplication
public abstract class GateBehaviorBase : MonoBehaviour, IGateBehavior
{
    protected Gate Gate { get; private set; }

    public virtual void OnInitialize(Gate gate, InlineGateEffect info)
    {
        Gate = gate;
        if (info is InlineCompositeGate composite)
        {
            foreach (var sub in composite.subEffects)
                HandleInfo(sub);
        }
        else
        {
            HandleInfo(info);
        }
        AfterInitialize();
    }

    public virtual void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal) { }

    // Behaviors implement how they consume specific info types
    protected abstract void HandleInfo(InlineGateEffect info);

    // Optional hook once all infos are handled
    protected virtual void AfterInitialize() { }

    public virtual void OnDisabled(Gate gate){ }
}
