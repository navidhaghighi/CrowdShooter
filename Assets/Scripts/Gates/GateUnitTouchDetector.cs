using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GateUnitTouchDetector : GateBehaviorBase
{
    public Gate gate;
    [SerializeField] private float touchRange = 0.5f;

    // Drag behaviors into this array in the inspector
    [SerializeField] private MonoBehaviour[] reactionSources;

    private IGateHitUnitReaction[] reactions;

    private SoldierHerdController herd;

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
        if (herd == null || gate == null) return;

        foreach (var soldier in herd.GetAllSoldiers().ToList())
        {
            if (soldier == null) continue;

            if (IsTouchingGate(soldier.transform.position))
            {
                // Notify all reactions
                foreach (var reaction in reactions)
                {
                    if (reaction != null)
                        reaction.OnGateHitUnit(soldier, 1); // you can pass hit count or more context
                }
            }
        }
    }

    private bool IsTouchingGate(Vector3 unitPos)
    {
        float halfWidth = gate.Width * 0.5f;
        bool insideX = unitPos.x >= (gate.Position.x - halfWidth) && unitPos.x <= (gate.Position.x + halfWidth);
        bool closeEnoughZ = Mathf.Abs(unitPos.z - gate.Position.z) <= touchRange;
        return insideX && closeEnoughZ;
    }

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);
        enabled = false;
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
    }
}
