using UnityEngine;

public class AllSoldiersDeadCondition : MonoBehaviour, IFailureCondition
{
    private SoldierHerdController herd;

    void Start()
    {
        herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
    }

    public bool CheckFailure() => herd != null && herd.SoldierCount <= 0;
}
