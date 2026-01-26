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
        for (int i = 0; i < hitFXEntries.Length; i++)
        {
            var entry = hitFXEntries[i];

            var queue = new Queue<GameObject>();
            for (int j = 0; j < entry.poolSize; j++)
            {
                var obj = Instantiate(entry.hitFXPrefab);
                obj.SetActive(false);
                queue.Enqueue(obj);
            }
            hitFXPools[entry.gunType] = queue;

            // Cache longest duration once
            hitFXEntries[i].cachedLifetime = CalculatePrefabLifetime(entry.hitFXPrefab);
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

    private float CalculatePrefabLifetime(GameObject prefab)
    {
        float maxDuration = 0f;

        // Particle systems
        foreach (var ps in prefab.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = ps.main;
            if (main.loop) continue; // skip looping
            float duration = main.duration + main.startLifetime.constantMax;
            maxDuration = Mathf.Max(maxDuration, duration);
        }

        // TrailRenderers
        foreach (var tr in prefab.GetComponentsInChildren<TrailRenderer>(true))
        {
            maxDuration = Mathf.Max(maxDuration, tr.time);
        }

        // Animators (optional)
        foreach (var anim in prefab.GetComponentsInChildren<Animator>(true))
        {
            if (anim.runtimeAnimatorController != null)
            {
                var clips = anim.runtimeAnimatorController.animationClips;
                foreach (var clip in clips)
                    maxDuration = Mathf.Max(maxDuration, clip.length);
            }
        }

        if (maxDuration <= 0f) maxDuration = 1.5f; // fallback
        return maxDuration;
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
            // All trails busy → skip visual, but still apply damage
            return;
        }

        var newTrail = GetTrailFromPool(type);
        newTrail.Play(start, direction, distance, trailColor, trailSprite);

        activeTrails.Add(newTrail);
        StartCoroutine(ReleaseTrailWhenDone(type, newTrail));
    }

    private IEnumerator ReleaseTrailWhenDone(GunType type, BulletTrail trail)
    {
        // Wait until the trail disables itself (after FadeOutGlow)
        while (trail.gameObject.activeSelf)
            yield return null;

        activeTrails.Remove(trail);
        trailPools[type].Enqueue(trail);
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
        if (activeHitFX.Count >= maxConcurrentHitFX)
            return;

        var fx = GetHitFXFromPool(type);
        fx.transform.position = position;
        fx.transform.rotation = Quaternion.identity;

        activeHitFX.Add(fx);

        // Look up cached lifetime
        float delay = hitFXEntries.First(e => e.gunType == type).cachedLifetime;
        StartCoroutine(ReleaseHitFXAfterDelay(type, fx, delay));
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

    [HideInInspector] public float cachedLifetime; // computed once in Start
}

[System.Serializable]
public struct TrailEntry
{
    public GunType gunType;
    public GameObject trailPrefab;
    public int poolSize;
}

