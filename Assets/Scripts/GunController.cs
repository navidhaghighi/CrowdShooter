using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;
using static TargetingSystem2D;

public class GunController : MonoBehaviour
{
    public TargetDirection targetDirection = TargetDirection.Forward;
    private bool shouldShoot = false;   
    private int hitsThisFrame = 0;
    private int lastLoggedFrame = -1;


    public GunDatabase gunDatabase;
    public static GunController Instance;

    public enum GunType { Pistol, Shotgun, AK47, Laser }
    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;

    public float fireInterval = 0.3f;
    public int baseDamage = 1;
    private float timer;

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
        if (timer >= fireInterval&&shouldShoot)
        {

            // Fire from visual soldiers
            // GunController Update()
            foreach (var soldier in LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers().ToList())
            {
                TryFire(soldier, 1f); // or apply multiplier logic here
            }

            timer = 0f;
        }
    }

    public void StopShooting()
    {
        shouldShoot = false;
    }

    public void StartShooting()
    {
        ChangeGun(currentGun);
        shouldShoot = true;
        timer = fireInterval; // Force immediate fire on start
    }

    void TryFire(CombatUnit unit, float damageMultiplier)
    {
        const float gunRange = 20f;
        const float bulletSpeed = 40f; // units per second (tweak to match your trail speed)

        Vector3 start = unit.firePoint.position;

        Vector3 forward = (targetDirection == TargetDirection.Backward)
            ? Vector3.back
            : Vector3.forward;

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

            // ✅ Visual trail
            foreach (var reaction in gunShotReactions)
                reaction?.OnGunShot(start, forward, trailDistance);

            if (distanceToTarget <= gunRange)
            {
                int damage = Mathf.RoundToInt((baseDamage + upgradeLevel) * damageMultiplier);

                Vector3 hitPoint = new Vector3(unit.transform.position.x, target.Position.y, target.Position.z);
                Vector3 hitNormal = -forward;

                // ✅ Delay damage until bullet reaches target
                float travelTime = distanceToTarget / bulletSpeed;
                StartCoroutine(DelayedDamage(target, damage, hitPoint, hitNormal, travelTime));
            }
        }
        else
        {
            LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
                .OnSoldierShoot(start, forward, gunRange);

            foreach (var reaction in gunShotReactions)
                reaction?.OnGunShot(start, forward, gunRange);
        }
    }

    private IEnumerator DelayedDamage(ITargetable target, int damage, Vector3 hitPoint, Vector3 hitNormal, float delay)
    {
        yield return new WaitForSeconds(delay);
        target.TakeDamage(damage,hitPoint,hitNormal);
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
        foreach (var item in LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers())
        {
            item.SetGunType(newGun);
        }


    }

    public void ChangeShootDirection(TargetDirection direction)
    {
        targetDirection = direction;

    }





}
