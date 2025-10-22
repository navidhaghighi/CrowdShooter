using System.Linq;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public GunPrefabMapping[] gunPrefabs;
    private GameObject currentGunInstance;

    public enum GunType { Revolver,Pistol, Shotgun, AK47, Laser }
    public GunType currentGun = GunType.Revolver;
    public int upgradeLevel = 0;


    public CombatUnitManager unitManager;

    void Update()
    {
        foreach (var unit in unitManager.GetAllUnits().ToList())
        {
            if (unit == null) continue;
            unit.TickGun(Time.deltaTime);
        }
    }


    public void ApplyUpgrade(int amount)
    {
        upgradeLevel += amount;
        Debug.Log($"Gun upgraded to level {upgradeLevel}");
        // Optionally: modify fire rate, damage, visuals
    }

    public void ChangeGun(GunType newGun)
    {
        currentGun = newGun;
        upgradeLevel = 0;
        Debug.Log($"Gun changed to {newGun}");

       foreach (var unit in unitManager.GetAllUnits())
        {
            if (unit == null) continue;
           unit.SetGunType(newGun);
        }
    }


    public void OnGateActivated(GateEffectInfo effectType, int effectValue)
    {
        if(effectType is ChangeGunInfo)
            ChangeGun((GunType)effectValue);
    }
}
[System.Serializable]
public struct GunPrefabMapping
{
    public GunController.GunType type;
    public GameObject prefab;
}
