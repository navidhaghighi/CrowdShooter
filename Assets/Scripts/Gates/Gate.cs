using UnityEngine;

public class Gate : MonoBehaviour, ITargetable
{
    public int CurrentHealth => 1;
    public Vector3 Position => transform.position;
    public bool IsActiveTarget => gameObject.activeSelf;

    [SerializeField] private MonoBehaviour[] gateReactionSources;
    private IGateBehavior[] gateBehaviorReactions;
    [SerializeField] private MonoBehaviour widthSource;
    private IWidthSource widthProvider;

    public float Width => widthProvider?.GetWidth() ?? 1f;
    public virtual void Initialize(InlineGateEffect info)
    {
        try
        {
            // Only generic setup
            widthProvider = widthSource as IWidthSource;
            gateBehaviorReactions = System.Array.ConvertAll(gateReactionSources, x => x as IGateBehavior);

            foreach (var behavior in gateBehaviorReactions)
            {
                behavior.OnInitialize(this, info);
            }

            TargetingSystem2D.RegisterTarget(this);
        }
        catch (System.Exception ex)
        {
            // Log the exception so you can see what went wrong
            UnityEngine.Debug.LogError($"[Initialize] Exception occurred: {ex.Message}\n{ex.StackTrace}");
        }
    }

    public virtual void TakeDamage(int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        foreach (var behavior in gateBehaviorReactions)
            behavior.OnHit(this, amount, hitPoint, hitNormal);
    }

    public void Die()
    {
        DisableGate();
    }

    public void DisableGate()
    {
        foreach (var behavior in gateBehaviorReactions)
            behavior.OnDisabled(this);
        TargetingSystem2D.UnregisterTarget(this);
    }
}
