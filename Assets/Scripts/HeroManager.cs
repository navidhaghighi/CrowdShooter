using UnityEngine;

public class HeroManager : MonoBehaviour
{
    public Transform spawnParent; // Optional: parent for organization
    public Transform[] spawnPoints; // Optional: predefined positions
    public CombatUnitManager unitManager;
    public GunDatabase gunDatabase;

    public void SpawnHeroes(HeroData[] equippedHeroes)
    {
        //we no longer have anything such as heromanager because there are no heroes , only soldiers
        /*
        unitManager.SpawnUnits(
            equippedHeroes,
            hero => Resources.Load<GameObject>(hero.heroPrebabPath),
            (unit, heroData) =>
            {
                var hero = unit as Hero;
                hero?.Initialize(heroData.gunType, null, gunDatabase, OnHeroDied);
            }
        );*/
    }

    public void OnGateActivated(GateEffectInfo gateEffect , int effectValue)
    {
        if (gateEffect is HeroShieldGateInfo)
        {
            foreach (var hero in unitManager.GetAllUnits())
            {
                if (hero is Hero)
                {
                    var unitHero = hero as Hero;
                    unitHero.SetSheild(effectValue);
                }
            }
        }
    }



    public void OnHeroDied(CombatUnit hero)
    {

    }
}
