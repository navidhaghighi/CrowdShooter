using UnityEngine;

public class StatusEffectColorReaction : MonoBehaviour, IStatusEffectReaction
{
    [SerializeField]
    private Renderer objectRenderer;
    private Color originalColor;

    private void Awake()
    {
        if (objectRenderer != null && objectRenderer.material.HasProperty("_BaseColor"))
            originalColor = objectRenderer.material.GetColor("_BaseColor");
    }

    public void OnEffectApplied(GunEffectType effect, GameObject enemy)
    {
        if (objectRenderer == null || !objectRenderer.material.HasProperty("_BaseColor")) return;

        Color newColor = originalColor;
        switch (effect)
        {
            case GunEffectType.Stun: newColor = Color.cyan; break;
            case GunEffectType.Slow: newColor = Color.blue; break;
            case GunEffectType.Burn: newColor = Color.red; break;
            case GunEffectType.Poison: newColor = Color.green; break;
        }

        objectRenderer.material.SetColor("_BaseColor", newColor);
    }

    public void OnEffectRemoved(GunEffectType effect, GameObject enemy)
    {
        if (objectRenderer == null || !objectRenderer.material.HasProperty("_BaseColor")) return;
        objectRenderer.material.SetColor("_BaseColor", originalColor);
    }
}