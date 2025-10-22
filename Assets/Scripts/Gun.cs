using UnityEngine;

public class Gun : MonoBehaviour
{
    protected float fireInterval;
    protected GameObject impactVFXPrefab;
    protected Transform bulletParent;

    protected float timer;
    public GunController.GunType gunType;

    [SerializeField] protected float maxRange = 50f;
    [SerializeField] protected int damageAmount;
    private LayerMask hitMask;
    [SerializeField] protected Transform firePoint;

    public virtual void Initialize(GunData data, Transform parent)
    {
        this.hitMask = data.hitMask;
        damageAmount = Mathf.RoundToInt(data.damage);
        impactVFXPrefab = data.impactVFXPrefab;
        gunType = data.type;
        fireInterval = data.fireRate;
        bulletParent = parent;
    }

    public GunController.GunType GetGunType()
    {
        return gunType;
    }

    public void Tick(float deltaTime, Vector3 position, Vector3 direction)
    {
        timer += deltaTime;
        if (timer >= fireInterval)
        {
            Fire(position, direction);
            timer = 0f;
        }
    }

    public bool IsFiring()
    {
        return true;
    }

    protected void Fire(Vector3 position, Vector3 direction)
    {
        Ray ray = new Ray(position, direction);
        if (Physics.Raycast(ray, out RaycastHit hit, maxRange, hitMask))
        {
            var damageable = hit.collider.GetComponent<IDamageable>();
            damageable?.TakeDamage(damageAmount);

            SpawnImpactFX(hit.point, hit.normal);
        }

        SpawnBulletTrail(position, direction);
        SpawnMuzzleFlash(position, direction);
    }

    protected void SpawnImpactFX(Vector3 position, Vector3 normal)
    {
        if (impactVFXPrefab == null || bulletParent == null) return;

        GameObject fx = Instantiate(impactVFXPrefab, position, Quaternion.LookRotation(normal), bulletParent);
        Destroy(fx, 1.5f); // Optional: auto-destroy after 1.5 seconds
    }


    void SpawnBulletTrail(Vector3 start, Vector3 direction)
    {
        Vector3 end = start + direction * maxRange;

        if (Physics.Raycast(new Ray(start, direction), out RaycastHit hit, maxRange, hitMask))
        {
            end = hit.point;
        }

        GameObject trailObj = Instantiate(Resources.Load<GameObject>("VFX/Trails/BulletTrail"));
        var trail = trailObj.GetComponent<BulletTrail>();
        trail.Initialize(start, end);
    }




    protected void SpawnMuzzleFlash(Vector3 position, Vector3 direction)
    {
        // You can add a pooled VFX or animation trigger here
    }
}
