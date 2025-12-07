using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FXPoolManager : MonoBehaviour
{
    public static FXPoolManager Instance;
    public GameObject bulletTrailPrefab;
    public GameObject hitFXPrefab;

    public int maxConcurrentTrails = 12;
    private List<BulletTrail> activeTrails = new();

    private Queue<BulletTrail> trailPool = new();

    void Start()
    {
        Instance = this;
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




    public void SpawnBulletTrail(Vector3 start, Vector3 direction, float distance, Color trailColor)
    {
        if (activeTrails.Count >= maxConcurrentTrails)
            return;

        // ✅ Check if a trail already exists at this X position (within tolerance)
        float tolerance = 0.05f; // adjust based on spacing
        foreach (var trail in activeTrails)
        {
            if (trail == null) continue;
            float existingX = trail.transform.position.x;
            if (Mathf.Abs(existingX - start.x) <= tolerance)
            {
                // Already a trail at this X → skip
                return;
            }
        }

        // ✅ Compute end point using direction
        Vector3 end = start + direction.normalized * distance;

        // ✅ Spawn new trail only if no duplicate X
        var newTrail = GetTrailFromPool();
        newTrail.Play(start,direction, distance, trailColor); // assume Play now takes start→end

        activeTrails.Add(newTrail);
        StartCoroutine(ReleaseTrailAfterDelay(newTrail, 0.5f));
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
