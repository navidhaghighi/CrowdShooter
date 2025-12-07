using UnityEngine;
using System.Collections.Generic;

public class CameraTargetProvider : MonoBehaviour
{
    public Transform formationRoot;

    public Transform GetTarget()
    {
        List<Soldier> units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers();
        if(units == null ||units!=null&& units.Count == 0)
            return null;
        return units[0].transform;

    }
}
