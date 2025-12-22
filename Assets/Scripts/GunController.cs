using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;
using static TargetingSystem2D;

public class GunController : MonoBehaviour
{
    private GunType defaultGun;   // ✅ new field

    private Coroutine gunRevertRoutine;
    private GunType previousGun;
    public TargetDirection targetDirection = TargetDirection.Forward;
    private bool shouldShoot = false;

    public GunDatabase gunDatabase;
    public static GunController Instance;

    public enum GunType { Pistol, SMG, Shotgun, AK47, Laser, FrostBlaster }

    // ✅ New enum for effects

    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;
    public int gunDuration = 5; // in seconds

    public float fireInterval;
    public int baseDamage = 1;
    private float timer;

    public Action<GunType> onGunChanged;

    [SerializeField] private MonoBehaviour[] gunShotReactionSources;
    private IGunShotReaction[] gunShotReactions;

    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    [SerializeField] private MonoBehaviour[] gunShotTargetReactionSources;
    private IGunShotTarget[] gunShotTargetReactions;

    void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (gunDatabase != null)
        {
            fireInterval = gunDatabase.GetGun(currentGun).fireRate;
        }
        else
        {
            fireInterval = 0.3f; // fallback default
        }
    }

    void Start()
    {
        gunShotTargetReactions = Array.ConvertAll(gunShotTargetReactionSources, x => x as IGunShotTarget);
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);
        gunShotReactions = Array.ConvertAll(gunShotReactionSources, x => x as IGunShotReaction);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval && shouldShoot)
        {
            foreach (var soldier in LevelContext.Instance
                     .GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
                     .GetAllSoldiers().ToList())
            {
                TryFire(soldier, 1f);
            }

            timer = 0f;
        }
    }

    public void StopShooting() => shouldShoot = false;

    public void StartShooting()
    {
        shouldShoot = true;
        timer = fireInterval; // Force immediate fire on start
    }

    void TryFire(CombatUnit unit, float damageMultiplier)
    {
        const float gunRange = 20f;
        const float bulletSpeed = 40f;

        Vector3 start = unit.firePoint.position;
        Vector3 forward = (targetDirection == TargetDirection.Backward) ? Vector3.back : Vector3.forward;

        float trailDistance = gunRange;

        var target = TargetingSystem2D.ResolveTarget(
            unit.transform.position.x,
            unit.transform.position.z,
            gunRange,
            targetDirection
        );

        if (target != null)
        {
            Vector3 toTarget = target.Position - unit.transform.position;
            float distanceToTarget = toTarget.magnitude;
            trailDistance = Mathf.Min(distanceToTarget, gunRange);

            foreach (var reaction in gunShotReactions)
                reaction?.OnGunShot(currentGun, start, forward, trailDistance);

            if (distanceToTarget <= gunRange)
            {
                int damage = DamageCalculator.CalculateDamage(gunDatabase, currentGun, damageMultiplier);

                Vector3 hitPoint = new Vector3(unit.transform.position.x, target.Position.y, target.Position.z);
                Vector3 hitNormal = -forward;

                float travelTime = distanceToTarget / bulletSpeed;
                StartCoroutine(DelayedDamage(target, damage, hitPoint, hitNormal, travelTime));
            }
        }
        else
        {
            LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
                .OnSoldierShoot(start, forward, gunRange);

            foreach (var reaction in gunShotReactions)
                reaction?.OnGunShot(currentGun, start, forward, gunRange);
        }
    }

    private IEnumerator DelayedDamage(ITargetable target, int damage, Vector3 hitPoint, Vector3 hitNormal, float delay)
    {
        yield return new WaitForSeconds(delay);
        target.TakeDamage(damage, hitPoint, hitNormal);
        foreach (var item in gunShotTargetReactions)
        {
            item.OnGunShotTarget(target, damage);
        }
    }

    public void SetDefaultGun(GunType newGun)
    {
        defaultGun = newGun;
        var gunData = gunDatabase.GetGun(newGun);
        fireInterval = gunData.fireRate;
        baseDamage = gunData.damage;
        currentGun = newGun;

        foreach (var reaction in gunChangeReactions)
            (reaction as IGunChangeReaction)?.OnGunInitialized(newGun);

        onGunChanged?.Invoke(newGun);
    }

    public void ChangeGun(GunType newGun)
    {
        if (gunRevertRoutine != null)
            StopCoroutine(gunRevertRoutine);

        previousGun = currentGun;

        var gunData = gunDatabase.GetGun(newGun);
        fireInterval = gunData.fireRate;
        baseDamage = gunData.damage;
        currentGun = newGun;
        upgradeLevel = 0;

        Debug.Log($"Gun changed to {newGun} (Damage {baseDamage}, FireRate {fireInterval})");

        foreach (var reaction in gunChangeReactions)
            reaction?.OnGunChange(newGun, gunDuration);

        onGunChanged?.Invoke(newGun);

        foreach (var item in LevelContext.Instance
                 .GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
                 .GetAllSoldiers())
        {
            item.SetGunType(newGun);
        }

        gunRevertRoutine = StartCoroutine(RevertGunAfterDelay(gunDuration));
    }

    private IEnumerator RevertGunAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        var gunData = gunDatabase.GetGun(defaultGun);
        fireInterval = gunData.fireRate;
        baseDamage = gunData.damage;
        currentGun = defaultGun;
        upgradeLevel = 0;

        Debug.Log($"Gun reverted to default {defaultGun}");

        foreach (var reaction in gunChangeReactions)
            reaction?.OnGunChange(defaultGun, 0);

        onGunChanged?.Invoke(defaultGun);

        foreach (var item in LevelContext.Instance
                 .GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
                 .GetAllSoldiers())
        {
            item.SetGunType(defaultGun);
        }

        gunRevertRoutine = null;
    }

    public void ChangeShootDirection(TargetDirection direction)
    {
        targetDirection = direction;
    }
}