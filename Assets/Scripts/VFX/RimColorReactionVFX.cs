using UnityEngine;

public class RimColorReactionVFX : MonoBehaviour, IGateValueReaction
{
    [Header("Renderers with rim-enabled materials")]
    [SerializeField] private Renderer[] targetRenderers;

    [Header("Rim FX Settings")]
    [SerializeField] private Color unlockedRimColor = Color.cyan;
    [SerializeField] private float rimIntensity = 1.5f;

    private bool rimApplied = false;

    public void OnGateValueChanged(int value)
    {
        if (value <= 0 && !rimApplied)
        {
            ApplyRimEffect();
            rimApplied = true;
        }
    }
    [ContextMenu("Apply Rim Effect")]
    public void ApplyRimEffect()
    {
        foreach (var renderer in targetRenderers)
        {
            foreach (var mat in renderer.materials)
            {
                if (mat.HasProperty("_RimColor"))
                    mat.SetColor("_RimColor", unlockedRimColor);

                if (mat.HasProperty("_RimPower"))
                    mat.SetFloat("_RimPower", rimIntensity);

                if (mat.HasProperty("_EmissionColor"))
                    mat.SetColor("_EmissionColor", unlockedRimColor * rimIntensity);
            }
        }
    }
}
