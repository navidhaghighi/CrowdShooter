using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FXPoolManager : MonoBehaviour
{
    public GameObject bulletTrailPrefab;
    public GameObject hitFXPrefab;

    public int maxConcurrentTrails = 12;
    private List<BulletTrail> activeTrails = new();

    private Queue<BulletTrail> trailPool = new();

    void Start()
    {
        for (int i = 0; i < maxConcurrentTrails; i++)
        {
            var obj = Instantiate(bulletTrailPrefab);
            obj.SetActive(false);
            var trail = obj.GetComponent<BulletTrail>();
            trailPool.Enqueue(trail);
        }
    }



    private BulletTrail GetTrailFromPool()
    {
        while (trailPool.Count > 0)
        {
            var trail = trailPool.Dequeue();
            if (trail != null)
            {
                trail.gameObject.SetActive(true);
                return trail;
            }
        }

        var obj = Instantiate(bulletTrailPrefab);
        return obj.GetComponent<BulletTrail>();
    }




    public void SpawnBulletTrail(Vector3 start, float distance)
    {
        if (activeTrails.Count >= maxConcurrentTrails)
        {
            return;
        }

        var trail = GetTrailFromPool();
        trail.Play(start, distance);

        activeTrails.Add(trail);

        StartCoroutine(ReleaseTrailAfterDelay(trail, 0.5f));
    }



    IEnumerator ReleaseTrailAfterDelay(BulletTrail trail, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (trail != null)
        {
            trail.gameObject.SetActive(false);
            activeTrails.Remove(trail);
            trailPool.Enqueue(trail);
        }
    }


    public void SpawnHitFX(Vector3 position)
    {
        var fx = Instantiate(hitFXPrefab, position, Quaternion.identity);
        StartCoroutine(DespawnAfter(fx, 1.5f));
    }

    IEnumerator DespawnAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null)
            obj.SetActive(false); // ✅ This disables the spawned FX object
    }

}
