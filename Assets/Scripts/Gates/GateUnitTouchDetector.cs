using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GateUnitTouchDetector : GateBehaviorBase
{
    private int currentValue;
    [SerializeField] private float touchRange = 0.5f;

    // Drag behaviors into this array in the inspector
    [SerializeField] private MonoBehaviour[] reactionSources;

    private IGateHitUnitReaction[] reactions;

    private SoldierHerdController herd;
    [SerializeField]
    private bool disableOnTouchPositive = true;
    [SerializeField]
    private bool disableOnTouchNegative = false;

    void Awake()
    {
        // Convert MonoBehaviours to IGateHitUnitReaction
        reactions = System.Array.ConvertAll(reactionSources, x => x as IGateHitUnitReaction);
    }

    private void Start()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);

    }

    void Update()
    {
        if (herd == null || Gate == null) return;

        foreach (var soldier in herd.GetAllSoldiers().ToList())
        {
            if (soldier == null) continue;

            if (IsTouchingGate(soldier.transform.position))
            {
                // Notify all reactions
                foreach (var reaction in reactions)
                {
                    if (reaction != null)
                        reaction.OnGateHitUnit(soldier); // you can pass hit count or more context

                }
                if (disableOnTouchPositive && currentValue > 0)
                    Gate.DisableGate();
                if (disableOnTouchNegative && currentValue < 0)
                    Gate.DisableGate();
            }
        }
    }

    private bool IsTouchingGate(Vector3 unitPos)
    {
        float halfWidth = Gate.Width * 0.5f;
        bool insideX = unitPos.x >= (Gate.Position.x - halfWidth) && unitPos.x <= (Gate.Position.x + halfWidth);
        bool closeEnoughZ = Mathf.Abs(unitPos.z - Gate.Position.z) <= touchRange;
        return insideX && closeEnoughZ;
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(Gate);
        enabled = false;
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
    }

}
