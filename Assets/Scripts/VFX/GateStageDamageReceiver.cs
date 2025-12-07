using UnityEngine;

public class GateStageDamageReceiver : MonoBehaviour, IGateStageChangedReaction
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Material damageMaterial; // optional override

    private Material originalMaterial;

    void Awake()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        if (targetRenderer != null)
            originalMaterial = targetRenderer.material;
    }

    public void OnGateStageChanged(int requiredHits)
    {
        Debug.Log($"[GateStageDamageReceiver] Gate requiredHits now {requiredHits}");

        if (targetRenderer != null)
        {
            if (damageMaterial != null)
                targetRenderer.material = damageMaterial;

            // Damage factor based on remaining hits
            float damageFactor = 1f - (requiredHits / 20f); // scale however you like
            targetRenderer.material.SetFloat("_DamageAmount", damageFactor);
        }

        if (requiredHits <= 0)
        {
            Debug.Log("[GateStageDamageReceiver] Gate destroyed");
            Destroy(gameObject);
        }
    }
}
