using UnityEngine;

public class GunController : MonoBehaviour
{
    public GunPrefabMapping[] gunPrefabs;
    private GameObject currentGunInstance;

    public enum GunType { Pistol, Shotgun, Rifle, Laser }
    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;

    public SoldierManager soldierManager;

    void Update()
    {
        foreach (var soldier in soldierManager.GetAllSoldiers())
        {
            if(soldier == null) continue;   
            var soldierComp = soldier.GetComponent<Soldier>();
            if(soldierComp == null) continue;
            soldierComp?.TickGun(Time.deltaTime);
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

        // Destroy old gun instance if any
        if (currentGunInstance != null)
        {
            Destroy(currentGunInstance);
        }

        // Find and instantiate the new prefab
        foreach (var mapping in gunPrefabs)
        {
            if (mapping.type == newGun && mapping.prefab != null)
            {
                currentGunInstance = Instantiate(mapping.prefab, transform);
                break;
            }
        }
    }


    public void OnGateActivated(GateSpawnInfo info, int hits)
    {
        switch (info.effectType)
        {
            case GateEffectType.ChangeGun:
                ChangeGun(info.newGunType);
                break;
            default:
                break;
        }
    }
}
[System.Serializable]
public struct GunPrefabMapping
{
    public GunController.GunType type;
    public GameObject prefab;
}
