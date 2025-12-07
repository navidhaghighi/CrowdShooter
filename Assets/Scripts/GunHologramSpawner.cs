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
                Transform parent = null;

                var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.GetAllSoldiers();
                CombatUnit hero = units != null && units.Count > 0 ? units[0] : null;

                if (hero != null)
                    parent = hero.transform;

                if (parent == null)
                {
                    Debug.LogWarning("No valid parent found for hologram spawn.");
                    return;
                }

                // 🧠 Spawn as child with local offset above head
                Vector3 localOffset = Vector3.up * 3f;
                GameObject holo = Instantiate(entry.hologramPrefab, parent);
                holo.transform.localPosition = localOffset;
                holo.transform.localRotation = Quaternion.identity;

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
