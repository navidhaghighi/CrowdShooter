using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GunController;

public class FXPoolManager : MonoBehaviour
{

    [SerializeField] private TrailEntry[] trailEntries;
    private Dictionary<GunType, Queue<BulletTrail>> trailPools = new();

    public static FXPoolManager Instance;
    public GameObject bulletTrailPrefab;
    public GameObject hitFXPrefab;

    private Queue<GameObject> hitFXPool = new();
    public int maxConcurrentHitFX = 20; // tune as needed
    public int maxConcurrentTrails = 12;
    private List<BulletTrail> activeTrails = new();
    private List<GameObject> activeHitFX = new();

    private Queue<BulletTrail> trailPool = new();

    [SerializeField] private HitFXEntry[] hitFXEntries;
    private Dictionary<GunType, Queue<GameObject>> hitFXPools = new();


    void Start()
    {
        Instance = this;

        // Hit FX pools
        foreach (var entry in hitFXEntries)
        {
            var queue = new Queue<GameObject>();
            for (int i = 0; i < entry.poolSize; i++)
            {
                var obj = Instantiate(entry.hitFXPrefab);
                obj.SetActive(false);
                queue.Enqueue(obj);
            }
            hitFXPools[entry.gunType] = queue;
        }

        // Trail pools
        foreach (var entry in trailEntries)
        {
            var queue = new Queue<BulletTrail>();
            for (int i = 0; i < entry.poolSize; i++)
            {
                var obj = Instantiate(entry.trailPrefab);
                obj.SetActive(false);
                var trail = obj.GetComponent<BulletTrail>();
                queue.Enqueue(trail);
            }
            trailPools[entry.gunType] = queue;
        }
    }



    private BulletTrail GetTrailFromPool(GunType type)
    {
        if (trailPools.TryGetValue(type, out var pool) && pool.Count > 0)
        {
            var trail = pool.Dequeue();
            trail.gameObject.SetActive(true);
            return trail;
        }

        // fallback: find prefab entry and instantiate
        var prefab = System.Array.Find(trailEntries, e => e.gunType == type).trailPrefab;
        return Instantiate(prefab).GetComponent<BulletTrail>();
    }

    // ✅ Now accepts both color and sprite
    public void SpawnBulletTrail(GunType type, Vector3 start, Vector3 direction, float distance, Color trailColor, Sprite trailSprite)
    {
        if (activeTrails.Count >= maxConcurrentTrails)
        {
            var oldest = activeTrails[0];
            activeTrails.RemoveAt(0);
            oldest.gameObject.SetActive(false);
            trailPools[type].Enqueue(oldest);
        }

        var newTrail = GetTrailFromPool(type);
        newTrail.Play(start, direction, distance, trailColor, trailSprite);

        activeTrails.Add(newTrail);
        StartCoroutine(ReleaseTrailAfterDelay(type, newTrail, 0.5f));
    }

    private IEnumerator ReleaseTrailAfterDelay(GunType type, BulletTrail trail, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (trail != null)
        {
            trail.gameObject.SetActive(false);
            activeTrails.Remove(trail);
            trailPools[type].Enqueue(trail);
        }
    }

    private GameObject GetHitFXFromPool(GunType type)
    {
        if (hitFXPools.TryGetValue(type, out var pool) && pool.Count > 0)
        {
            var fx = pool.Dequeue();
            fx.SetActive(true);
            return fx;
        }

        // fallback: find prefab entry and instantiate
        var prefab = System.Array.Find(hitFXEntries, e => e.gunType == type).hitFXPrefab;
        return Instantiate(prefab);
    }


    public void SpawnHitFX(GunType type, Vector3 position)
    {
        // Limit concurrent hit FX
        if (activeHitFX.Count >= maxConcurrentHitFX)
            return;

        var fx = GetHitFXFromPool(type);
        fx.transform.position = position;
        fx.transform.rotation = Quaternion.identity;

        activeHitFX.Add(fx);
        StartCoroutine(ReleaseHitFXAfterDelay(type, fx, 1.5f));
    }


    private IEnumerator ReleaseHitFXAfterDelay(GunType type, GameObject fx, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (fx != null)
        {
            fx.SetActive(false);
            activeHitFX.Remove(fx);
            hitFXPools[type].Enqueue(fx);
        }
    }


    IEnumerator DespawnAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null)
            obj.SetActive(false);
    }
}
[System.Serializable]
public struct HitFXEntry
{
    public GunType gunType;
    public GameObject hitFXPrefab;
    public int poolSize;
}

[System.Serializable]
public struct TrailEntry
{
    public GunType gunType;
    public GameObject trailPrefab;
    public int poolSize;
}

