using UnityEngine;
using System.Collections.Generic;

public class CameraTargetProvider : MonoBehaviour
{
    public Transform formationRoot;
    public CombatUnitManager unitManager;

    public Transform GetTarget()
    {
        List<CombatUnit> units = unitManager.GetAllUnits();

        if (units.Count == 1)
            return units[0].transform;

        return formationRoot;
    }
}
