using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;

public class GunController : MonoBehaviour
{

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

    [SerializeField] private MonoBehaviour[] gunShotReactionSources;
    private IGunShotReaction[] gunShotReactions;

    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);
        gunShotReactions = Array.ConvertAll(gunShotReactionSources, x => x as IGunShotReaction);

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
            // GunController Update()
            foreach (var soldier in unitManager.GetAllUnits().OfType<Soldier>().ToList())
            {
                TryFire(soldier, 1f); // or apply multiplier logic here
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
        const float gunRange = 20f; // max shooting range

        float unitZ = unit.transform.position.z;
        Vector3 start = unit.firePoint.position;
        float trailDistance = gunRange; // default trail capped to range

        // Resolve target within range
        var target = TargetingSystem2D.ResolveFrontmostTarget(unit.transform.position.x, unitZ, gunRange);

        if (target != null)
        {
            float distanceToTarget = target.Position.z - unitZ;

            // ✅ Clamp trail distance to either target distance or gunRange
            trailDistance = Mathf.Min(distanceToTarget, gunRange);

            // ✅ Apply gun shot reactions (visuals)
            foreach (var reaction in gunShotReactions)
            {
                reaction?.OnGunShot(start, trailDistance);
            }

            // ✅ Only shoot if target is within range
            if (distanceToTarget <= gunRange)
            {
                int damage = Mathf.RoundToInt((baseDamage + upgradeLevel) * damageMultiplier);
                target.TakeDamage(damage);
                Debug.LogWarning($"Unit {unit.name} fired at target {target.Position}, distance={distanceToTarget}");
            }
        }
        else
        {
            // ✅ No target in range, still show capped trail if desired
            foreach (var reaction in gunShotReactions)
            {
                reaction?.OnGunShot(start, gunRange);
            }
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
            ChangeGunInfo info = payload.gateInfo as ChangeGunInfo;
            if (info.requiredHits <= 0)//only change gun if soldiers had shot the gate completely
            {
                ChangeGunInfo changeGunInfo = payload.gateInfo as ChangeGunInfo;
                ChangeGun(changeGunInfo.newGunType);
            }
        }
    }
}
