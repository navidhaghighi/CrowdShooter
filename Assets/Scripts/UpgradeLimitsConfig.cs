using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Config/UpgradeLimitConfig")]
public class UpgradeLimitConfig : ScriptableObject
{
    [System.Serializable]
    public class PlanetUpgradeLimits
    {
        public PlanetType planet;   // explicit planet enum
        public int maxSoldiers;
        public int maxAttack;
        public int maxDefense;
        public int maxIncomeUpgrade;
    }

    [Header("Planet Level Limits")]
    public List<PlanetUpgradeLimits> limitsPerPlanet = new List<PlanetUpgradeLimits>();

    public PlanetUpgradeLimits GetLimits(PlanetType planet)
    {
        foreach (var entry in limitsPerPlanet)
        {
            if (entry.planet == planet)
                return entry;
        }

        Debug.LogWarning($"No limits defined for planet {planet}, returning empty defaults.");
        return new PlanetUpgradeLimits();
    }
}