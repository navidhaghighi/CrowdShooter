using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;

public class GunController : MonoBehaviour
{
    private SoldierGroup soldierGroup => unitManager.GetSoldierGroup(); // You’ll expose this from CombatUnitManager

    public GunDatabase gunDatabase;
    public static GunController Instance;

    public enum GunType { Pistol, Shotgun, AK47, Laser }
    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;

    public float fireInterval = 0.3f;
    public int baseDamage = 1;
    private float timer;

    public AudioSource audioSource;
    public CombatUnitManager unitManager;
    public FXPoolManager fxPool;
    public Action<GunType> onGunChanged;


    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);

    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            int unitsFired = 0;

            // Fire from heroes
            foreach (var unit in unitManager.GetAllUnits().ToList())
            {
                if (unit is Hero)
                {
                    TryFire(unit, 1f); // No multiplier for hero
                    unitsFired++;
                }
            }

            // Fire from visual soldiers
            foreach (var soldier in soldierGroup.visualSoldiers.ToList())
            {
                TryFire(soldier, soldierGroup.DamageMultiplier);
                unitsFired++;
            }

            timer = 0f;
        }
    }


    public void StartShooting()
    {
        ChangeGun(currentGun);
        timer = fireInterval; // Force immediate fire on start
    }

    void TryFire(CombatUnit unit, float damageMultiplier)
    {
        float unitZ = unit.transform.position.z;
        Vector3 start = unit.firePoint.position;
        float trailDistance = 10f; // default

        var target = TargetingSystem2D.ResolveFrontmostTarget(unit.transform.position.x, unitZ);

        if (target != null && target.Position.z > unitZ)
        {
            trailDistance = target.Position.z - unitZ;
        }

        fxPool.SpawnBulletTrail(start, trailDistance);

        if (target != null)
        {
            int damage = Mathf.RoundToInt((baseDamage + upgradeLevel) * damageMultiplier);

            target.TakeDamage(damage);
            fxPool.SpawnHitFX(target.Position);
            Debug.LogWarning("this unit is firing : " + unit.name + " target position " + target.Position);
        }
    }

    public void ApplyUpgrade(int amount)
    {
        upgradeLevel += amount;
        Debug.Log($"Gun upgraded to level {upgradeLevel}");
    }

    public void ChangeGun(GunType newGun)
    {
        foreach (var reaction in gunChangeReactions)
        {
            reaction?.OnGunChange(newGun);
        }
        fireInterval = gunDatabase.GetGun(newGun).fireRate;
        currentGun = newGun;
        upgradeLevel = 0;
        Debug.Log($"Gun changed to {newGun}");
        onGunChanged?.Invoke(newGun);
        foreach (var item in unitManager.GetAllUnits())
        {
            item.SetGunType(newGun);
        }


    }

    public void OnGateActivated(GateActivationPayload payload)
    {
        if (payload.gateInfo is ChangeGunInfo)
        {
            ChangeGunInfo changeGunInfo = payload.gateInfo as ChangeGunInfo;
            ChangeGun(changeGunInfo.newGunType);
        }
    }
}
