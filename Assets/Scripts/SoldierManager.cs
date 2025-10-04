using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SoldierManager : MonoBehaviour
{
    public static SoldierManager Instance;
    [Header("Soldier Setup")]
    public GameObject soldierPrefab;
    public Transform formationRoot; // Assign in Inspector
    public int columns = 5;
    public float spacing = 1.2f;

    [Header("Gun Setup")]
    public GunDatabase gunDatabase;
    private GunController.GunType defaultGunType;

    public List<Soldier> activeSoldiers = new List<Soldier>();

    public LevelData levelData;

    public event System.Action OnAllSoldiersDied;
    private void Awake()
    {
        Instance = this;
    }

    public void SetLevelDefaultGunType(GunController.GunType gunType)
    {
        defaultGunType = gunType;
    }

    public void ClearAll()
    {
        foreach (Soldier soldier in activeSoldiers)
        {
            if (soldier != null)
                Destroy(soldier.gameObject);
        }

        activeSoldiers.Clear();
    }

    public void SpawnSoldiers(int count)
    {
        int startIndex = activeSoldiers.Count;
        int total = startIndex + count;

        int rows = Mathf.CeilToInt((float)total / columns);
        int cols = Mathf.Min(columns, total);

        float gridWidth = (cols - 1) * spacing;
        float gridDepth = (rows - 1) * spacing;
        Vector3 centerOffset = new Vector3(gridWidth * 0.5f, 0f, gridDepth * 0.5f);

        for (int i = 0; i < count; i++)
        {
            int index = startIndex + i;
            int row = index / columns;
            int col = index % columns;

            Vector3 offset = new Vector3(col * spacing, 0f, row * spacing);
            Vector3 spawnPos = formationRoot.position + offset - centerOffset;

            GameObject obj = Instantiate(soldierPrefab, spawnPos, Quaternion.identity, formationRoot);
            var soldier = obj.GetComponent<Soldier>();

            if (soldier != null)
            {
                var gunData = gunDatabase.GetGun(defaultGunType);
                soldier.Initialize(defaultGunType, gunData?.gunPrefab, gunDatabase, OnSoldierDied);
                soldier.isStartingSoldier = (activeSoldiers.Count < levelData.startingSoldiers);
                activeSoldiers.Add(soldier);
            }

        }
    }

    public void KillSoldiers(int amount)
    {
        int killed = 0;
        int killCount = Mathf.Abs(amount); // Ensure it's positive

        for (int i = activeSoldiers.Count - 1; i >= 0 && killed < killCount; i--)
        {
            var soldier = activeSoldiers[i];
            if (!soldier.isStartingSoldier)
            {
                Destroy(soldier.gameObject);
                activeSoldiers.RemoveAt(i);
                killed++;
            }
        }
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="gateType"></param>
    /// <param name="gateDetail">when changing gun it indicates what gun to change to , when multiplying soldiers it indicates how many soldiers to add or decrease.</param>
    public void OnGateActivated(GateEffectType gateType,int gateDetail)
    {
        if(gateType == GateEffectType.ChangeGun)
            ChangeAllGuns((GunController.GunType)gateDetail); // Example: Change to Shotgun
        else if (gateType == GateEffectType.MultiplySoldiers)
        {
            if (gateDetail > 0)
                SpawnSoldiers(gateDetail);
            else if (gateDetail < 0)
                KillSoldiers(gateDetail);
        }
    }
    public void ChangeAllGuns(GunController.GunType type)
    {
        var gunData = gunDatabase.GetGun(type);
        if (gunData == null) return;

        foreach (var soldier in activeSoldiers)
        {
            soldier.SetGunType(type, gunData.gunPrefab);
        }
    }

    private void OnSoldierDied(Soldier soldier)
    {
        activeSoldiers.Remove(soldier);
        if (activeSoldiers.Count == 0)
        {
            AllSoldiersDied();
        }
    }

    public List<Soldier> GetAllSoldiers()
    {
        return activeSoldiers;
    }

    private void AllSoldiersDied()
    {
        Debug.Log("All soldiers have died!");
        OnAllSoldiersDied?.Invoke();
    }
}
