using UnityEngine;
using static GunController;
using System.Collections;

public class GunHologramSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct GunHologramEntry
    {
        public GunType gunType;
        public GameObject hologramPrefab;
    }

    [Header("Hologram Prefabs")]
    public GunHologramEntry[] holograms;

    [Header("Spawn Settings")]
    public Transform spawnAnchor; // optional: above hero’s head
    public float lifetime = 1.5f;
    public float collapseDuration = 0.5f;

    private void Start()
    {
        if (GunController.Instance != null)
            GunController.Instance.onGunChanged += SpawnHologram;
    }

    private void OnDestroy()
    {
        if (GunController.Instance != null)
            GunController.Instance.onGunChanged -= SpawnHologram;
    }

    private void SpawnHologram(GunType gunType)
    {
        foreach (var entry in holograms)
        {
            if (entry.gunType == gunType && entry.hologramPrefab != null)
            {
                Vector3 pos;
                Transform parent; 

                if (spawnAnchor != null)
                {
                    pos = spawnAnchor.position;
                    parent = spawnAnchor;
                }
                else
                {
                    // Default: spawn in camera view, slightly above center
                    Camera cam = Camera.main;
                    parent = cam != null ? cam.transform : null;
                    if (cam != null)
                    {
                        pos = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.6f, 3f));
                    }
                    else
                    {
                        pos = transform.position + Vector3.up * 2f;
                    }
                }

                GameObject holo = Instantiate(entry.hologramPrefab, pos, Quaternion.identity,parent.transform);

                // Run collapse animation and destroy
                StartCoroutine(CollapseAndDestroy(holo));

                break;
            }
        }
    }

    private IEnumerator CollapseAndDestroy(GameObject holo)
    {
        yield return new WaitForSeconds(lifetime);

        Vector3 startScale = holo.transform.localScale;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / collapseDuration;
            holo.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        Destroy(holo);
    }
}
