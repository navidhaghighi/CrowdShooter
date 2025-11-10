using UnityEngine;
using System.Collections.Generic;

public class CameraTargetProvider : MonoBehaviour
{
    public Transform formationRoot;
    public CombatUnitManager unitManager;

    public Transform GetTarget()
    {
        List<CombatUnit> units = unitManager.GetAllUnits();
        if(units == null ||units!=null&& units.Count == 0)
            return null;
        return units[0].transform;

    }
}
