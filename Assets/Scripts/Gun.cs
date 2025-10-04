using UnityEngine;

public class Gun : MonoBehaviour
{
    protected float fireInterval;
    protected GameObject bulletPrefab;
    [SerializeField]
    protected Transform bulletParent;

    protected float timer;

    public virtual void Initialize(GunData data, Transform parent)
    {
        fireInterval = data.fireRate;
        bulletPrefab = data.bulletPrefab;
        bulletParent = parent;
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

    protected void Fire(Vector3 position, Vector3 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, position + direction * 0.5f, Quaternion.identity, bulletParent);
        bullet.transform.forward = direction.normalized;
    }

}
