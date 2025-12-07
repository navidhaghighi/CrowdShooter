using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform bulletParent;

    public float fireInterval = 1f; // Seconds between volleys
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            FireAll();
            timer = 0f;
        }
    }

    void FireAll()
    {
        foreach (CombatUnit soldier in LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers())
        {
            SpawnBullet(soldier.transform.position, soldier.transform.forward);
        }
    }

    void SpawnBullet(Vector3 position, Vector3 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, position + direction * 0.5f, Quaternion.identity, bulletParent);
        bullet.transform.forward = direction.normalized;
    }

}
