using System.Collections;
using UnityEngine;

public class FXPoolManager : MonoBehaviour
{
    public GameObject bulletTrailPrefab;
    public GameObject hitFXPrefab;

    public void SpawnBulletTrail(Vector3 start)
    {
        var trail = Instantiate(bulletTrailPrefab);
        trail.GetComponent<BulletTrail>().Initialize(start);
    }

    public void SpawnHitFX(Vector3 position)
    {
        var fx = Instantiate(hitFXPrefab, position, Quaternion.identity);
        StartCoroutine(DespawnAfter(fx, 1.5f));
    }

    IEnumerator DespawnAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(obj);
    }
}
