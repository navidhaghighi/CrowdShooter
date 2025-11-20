using UnityEngine;

public class DomeExplosionBombReaction : MonoBehaviour, IBombReaction
{
    [Header("Dome Prefab")]
    [SerializeField] private GameObject domePrefab; // prefab with hemisphere mesh + material
    private Vector3 offset = new Vector3(0f, 0.5f, 0f); // slight Y offset to avoid z-fighting
    private float explosionRadius;

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        // Store radius for later
        this.explosionRadius = explosionRadius;
    }

    public void OnCountdownUpdate(float progress)
    {
        // Dome is not visible during countdown
    }

    public void OnExplode(GameObject bomb)
    {
        if (domePrefab == null) return;

        // Spawn dome prefab at bomb position
        var domeInstance = Instantiate(domePrefab, bomb.transform.position + offset, Quaternion.identity);

        // Pass radius info to the dome script
        var domeFx = domeInstance.GetComponent<DomeExplosionFX>();
        if (domeFx != null)
        {
            domeFx.Play(explosionRadius);
        }
    }
}
