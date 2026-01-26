using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;
using static TargetingSystem2D;

public class GunController : MonoBehaviour,IAttackUpgradeReaction
{
    private GunType defaultGun;   // ✅ new field

    private Coroutine gunRevertRoutine;
    private GunType previousGun;
    public TargetDirection targetDirection = TargetDirection.Forward;
    private bool shouldShoot = false;

    public GunDatabase gunDatabase;
    public static GunController Instance;

    public enum GunType { Pistol, SMG, Shotgun, AK47, Laser, FrostBlaster,GrenadeLauncher }

    // ✅ New enum for effects

    public GunData currentGun;

    public GunType currentGunType = GunType.Pistol;
    public int attackUpgradeLevel ;
    private float gunDuration = 5; // in seconds

    public float fireInterval;
    public int baseDamage = 1;
    private float timer;

    public Action<GunType> onGunChanged;

    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    [SerializeField] private MonoBehaviour[] gunShotTargetReactionSources;
    private IGunShotTarget[] gunShotTargetReactions;

    [SerializeField] private MonoBehaviour[] shootingReactionSources;
    private IShootingReaction[] shootingReactions;


    void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (gunDatabase != null)
        {
            fireInterval = gunDatabase.GetGun(currentGunType).fireRate;
        }
        else
        {
            fireInterval = 0.3f; // fallback default
        }
    }

    void Start()
    {

        shootingReactions = System.Array.ConvertAll(shootingReactionSources, x => x as IShootingReaction);
        gunShotTargetReactions = Array.ConvertAll(gunShotTargetReactionSources, x => x as IGunShotTarget);
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval && shouldShoot)
        {
            FireVolley();
            timer = 0f;
        }
    }

    private List<CombatUnit> GetLaneLeaders(TargetDirection dir, float xEpsilon = 0.01f)
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var soldiers = herd?.GetAllSoldiers();
        if (soldiers == null || soldiers.Count == 0) return new List<CombatUnit>();

        // Group by X (with epsilon tolerance to avoid float jitter)
        var lanes = new Dictionary<float, List<Soldier>>();

        foreach (var s in soldiers)
        {
            float x = s.transform.position.x;
            // find an existing lane whose X is "close enough"
            float key = x;
            foreach (var k in lanes.Keys)
            {
                if (Mathf.Abs(k - x) <= xEpsilon) { key = k; break; }
            }

            if (!lanes.TryGetValue(key, out var list))
            {
                list = new List<Soldier>();
                lanes[key] = list;
            }
            list.Add(s);
        }

        // Pick the lane leader: highest Z for forward, lowest Z for backward
        var leaders = new List<CombatUnit>();
        foreach (var kvp in lanes)
        {
            var laneSoldiers = kvp.Value;
            Soldier leader = (dir == TargetDirection.Forward)
                ? laneSoldiers.OrderByDescending(s => s.transform.position.z).First()
                : laneSoldiers.OrderBy(s => s.transform.position.z).First();

            leaders.Add(leader as CombatUnit);
        }

        // Optional: left-to-right ordering for consistent spawn order
        return leaders.OrderBy(cu => cu.transform.position.x).ToList();
    }

    void FireVolley()
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var soldiers = herd.GetAllSoldiers();
        if (soldiers.Count == 0) return;

        float gunRange = currentGun.gunRange;
        const float bulletSpeed = 40f;

        var laneLeaders = GetLaneLeaders(targetDirection);
        if (laneLeaders.Count == 0) return;

        Vector3 forward = (targetDirection == TargetDirection.Backward) ? Vector3.back : Vector3.forward;
        float refZ = GetHerdReferenceZ(targetDirection);

        // Resolve targets using the center lane (median X) for deterministic target selection
        float shooterX = (soldiers.Min(s => s.firePoint.position.x) + soldiers.Max(s => s.firePoint.position.x)) * 0.5f;
        var rowTargets = TargetingSystem2D.ResolveRowTargets(shooterX, refZ, gunRange, targetDirection);



        ITargetable firstTarget = rowTargets.FirstOrDefault();

        float trailDistance = gunRange;
        if (firstTarget != null)
        {
            float distanceToTarget = Mathf.Abs(firstTarget.Position.z - refZ);
            trailDistance = Mathf.Min(distanceToTarget, gunRange);

            int soldierCount = soldiers.Count;
            int damagePerSoldier = DamageCalculator.CalculateDamage(gunDatabase, currentGunType, 1f);
            int totalDamage = soldierCount * damagePerSoldier;

            float travelTime = trailDistance / bulletSpeed;

            // Spawn a trail per lane leader (one trail per unique X)
            foreach (var leader in laneLeaders)
            {
                Vector3 start = leader.firePoint.position;
                foreach (var reaction in gunShotTargetReactions)
                    reaction.OnGunShotTarget(firstTarget, totalDamage, start, forward, trailDistance);
            }
            Vector3 laneStart = laneLeaders[0].firePoint.position;
            if (firstTarget != null)
            {
                Debug.DrawLine(laneStart, firstTarget.Position, Color.blue, 0.1f);
            }
            StartCoroutine(DelayedDamage(totalDamage, forward, gunRange, travelTime));
        }
        else
        {
            // No target → still spawn max-range trails per lane
            foreach (var leader in laneLeaders)
            {
                Vector3 start = leader.firePoint.position;
                foreach (var reaction in gunShotTargetReactions)
                    reaction?.OnGunShotTarget(null, 0, start, forward, gunRange);
            }
        }
    }


    public void StopShooting()
    {
        shouldShoot = false;

        // Notify reactions
        foreach (var reaction in shootingReactions)
            reaction?.OnStopShooting();
    }

    public void StartShooting()
    {
        shouldShoot = true;
        timer = fireInterval; // Force immediate fire on start

        // Notify reactions
        foreach (var reaction in shootingReactions)
            reaction?.OnStartShooting();
    }


    private void ApplyAreaDamage(
        int totalDamage,
        Vector3 hitNormal,
        float gunRange,
        TargetingSystem2D.TargetDirection dir)
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var soldiers = herd?.GetAllSoldiers();
        if (soldiers == null || soldiers.Count == 0) return;

        float refZ = GetHerdReferenceZ(dir);

        var rowTargets = TargetingSystem2D.GetActiveTargets()
            .Where(t => t != null && t.IsActiveTarget)
            .Where(t =>
            {
                float halfWidth = Mathf.Max(t.Width * 0.5f, 0.1f);
                bool inX = (t.Position.x + halfWidth) >= soldiers.Min(s => s.firePoint.position.x)
                           && (t.Position.x - halfWidth) <= soldiers.Max(s => s.firePoint.position.x);
                bool inZ = (dir == TargetDirection.Forward)
                    ? t.Position.z > refZ && (t.Position.z - refZ) <= gunRange
                    : t.Position.z < refZ && (refZ - t.Position.z) <= gunRange;
                return inX && inZ;
            })
            .OrderBy(t => dir == TargetDirection.Forward ? t.Position.z : -t.Position.z)
            .ToList();

        if (rowTargets.Count == 0) return;

        // ✅ Special case: gates absorb all damage
        var firstTarget = rowTargets.First();
        if (firstTarget is Gate)
        {
            firstTarget.TakeDamage(totalDamage, firstTarget.Position, hitNormal);
            return;
        }

        int remainingDamage = totalDamage;
        int killsApplied = 0;
        // Example: square root growth
        int maxKillsPerVolley = Mathf.FloorToInt(Mathf.Sqrt(attackUpgradeLevel) * 2);

        const float rowEpsilon = 0.5f;
        var groupedRows = rowTargets
            .GroupBy(t => Mathf.Round(t.Position.z / rowEpsilon))
            .OrderBy(g => dir == TargetDirection.Forward ? g.Key : -g.Key);

        foreach (var row in groupedRows)
        {
            if (remainingDamage <= 0 || killsApplied >= maxKillsPerVolley)
                break;

            foreach (var target in row)
            {
                if (remainingDamage <= 0 || killsApplied >= maxKillsPerVolley)
                    break;

                int applied = Mathf.Min(remainingDamage, target.CurrentHealth);
                target.TakeDamage(applied, target.Position, hitNormal);
                remainingDamage -= applied;

                if (applied >= target.CurrentHealth)
                    killsApplied++;
            }
        }
    }
    private float GetHerdReferenceZ(TargetingSystem2D.TargetDirection dir)
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var soldiers = herd?.GetAllSoldiers();
        if (soldiers == null || soldiers.Count == 0) return 0f;

        // Frontmost Z for forward, backmost Z for backward
        return (dir == TargetingSystem2D.TargetDirection.Forward)
            ? soldiers.Max(s => s.transform.position.z)
            : soldiers.Min(s => s.transform.position.z);
    }

    private IEnumerator DelayedDamage(int damage, Vector3 hitNormal, float gunRange, float delay)
    {
        yield return new WaitForSeconds(delay);
        ApplyAreaDamage(damage, hitNormal, gunRange, targetDirection);
    }

    public void SetDefaultGun(GunType newGun)
    {
        defaultGun = newGun;
        var gunData = gunDatabase.GetGun(newGun);
        currentGun = gunData;
        fireInterval = gunData.fireRate;
        baseDamage = gunData.damage;
        currentGunType = newGun;

        foreach (var reaction in gunChangeReactions)
            (reaction as IGunChangeReaction)?.OnGunInitialized(newGun);

        onGunChanged?.Invoke(newGun);
    }

    public void ChangeGun(GunType newGun)
    {
        if (gunRevertRoutine != null)
            StopCoroutine(gunRevertRoutine);

        previousGun = currentGunType;

        var gunData = gunDatabase.GetGun(newGun);
        currentGun = gunData;

        fireInterval = gunData.fireRate;
        baseDamage = gunData.damage;
        currentGunType = newGun;
        gunDuration = gunData.duration;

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
        currentGunType = defaultGun;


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

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // Get herd and soldiers
        var herd = LevelContext.Instance?.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var soldiers = herd?.GetAllSoldiers();
        if (soldiers == null || soldiers.Count == 0) return;

        // Reference Z (frontmost or backmost soldier depending on direction)
        float refZ = GetHerdReferenceZ(targetDirection);

        // Herd X bounds
        float minX = soldiers.Min(s => s.firePoint.position.x);
        float maxX = soldiers.Max(s => s.firePoint.position.x);

        // Draw herd bounds
        Gizmos.color = Color.green;
        Vector3 herdCenter = new Vector3((minX + maxX) * 0.5f, soldiers[0].transform.position.y, refZ);
        Vector3 herdSize = new Vector3(maxX - minX, 0.1f, 0.1f);
        Gizmos.DrawWireCube(herdCenter, herdSize);

        // Draw gun range box
        Gizmos.color = Color.yellow;
        float gunRange = currentGun != null ? currentGun.gunRange : 10f;
        Vector3 rangeCenter;
        Vector3 rangeSize;

        if (targetDirection == TargetDirection.Forward)
        {
            rangeCenter = new Vector3((minX + maxX) * 0.5f, soldiers[0].transform.position.y, refZ + gunRange * 0.5f);
            rangeSize = new Vector3(maxX - minX, 0.1f, gunRange);
        }
        else
        {
            rangeCenter = new Vector3((minX + maxX) * 0.5f, soldiers[0].transform.position.y, refZ - gunRange * 0.5f);
            rangeSize = new Vector3(maxX - minX, 0.1f, gunRange);
        }

        Gizmos.DrawWireCube(rangeCenter, rangeSize);

        // Draw potential targets (filtered like ApplyAreaDamage)
        var rowTargets = TargetingSystem2D.GetActiveTargets()
            .Where(t => t != null && t.IsActiveTarget)
            .Where(t =>
            {
                float halfWidth = Mathf.Max(t.Width * 0.5f, 0.1f);
                bool inX = (t.Position.x + halfWidth) >= minX && (t.Position.x - halfWidth) <= maxX;
                bool inZ = (targetDirection == TargetDirection.Forward)
                    ? t.Position.z > refZ && (t.Position.z - refZ) <= gunRange
                    : t.Position.z < refZ && (refZ - t.Position.z) <= gunRange;
                return inX && inZ;
            })
            .OrderBy(t => targetDirection == TargetDirection.Forward ? t.Position.z : -t.Position.z)
            .ToList();

        // Draw all filtered targets
        Gizmos.color = Color.red;
        foreach (var target in rowTargets)
        {
            Gizmos.DrawWireSphere(target.Position, target.Width * 0.5f);
        }

        // Draw first target line (cyan for enemies, magenta for gates)
        var firstTarget = rowTargets.FirstOrDefault();
        if (firstTarget != null)
        {
            Gizmos.color = (firstTarget is Gate) ? Color.magenta : Color.cyan;
            Gizmos.DrawLine(herdCenter, firstTarget.Position);
        }

        // Optional: draw a horizontal line at refZ to visualize herd front/back
        Gizmos.color = Color.white;
        Gizmos.DrawLine(new Vector3(minX, herdCenter.y, refZ), new Vector3(maxX, herdCenter.y, refZ));
    }

    public void ChangeShootDirection(TargetDirection direction)
    {
        targetDirection = direction;
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        attackUpgradeLevel = newLevel;
    }

    public void OnAttackInitialized(int level)
    {
        attackUpgradeLevel = level;
    }
}