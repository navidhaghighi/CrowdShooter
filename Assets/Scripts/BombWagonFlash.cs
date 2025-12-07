using System.Collections;
using UnityEngine;

public class BombWagonFlash : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    // Cache original color per renderer
    private MaterialPropertyBlock sharedBlock;
    private Color[] originalColors;
    private bool isFlashing;

    void Awake()
    {
        if (targetRenderers == null) return;

        sharedBlock = new MaterialPropertyBlock();
        originalColors = new Color[targetRenderers.Length];

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            var r = targetRenderers[i];
            if (r == null) { originalColors[i] = Color.white; continue; }

            // Read current property block first
            r.GetPropertyBlock(sharedBlock);

            // Try to get _Color from block; if not present, fall back to material color
            if (sharedBlock.HasProperty("_Color"))
            {
                originalColors[i] = sharedBlock.GetColor("_Color");
            }
            else if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_Color"))
            {
                originalColors[i] = r.sharedMaterial.GetColor("_Color");
            }
            else
            {
                // Fallback to white if shader doesn’t expose _Color
                originalColors[i] = Color.white;
            }
        }
    }

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (!isFlashing && targetRenderers != null && targetRenderers.Length > 0)
            StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        isFlashing = true;

        // Set flash
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            var r = targetRenderers[i];
            if (r == null) continue;

            r.GetPropertyBlock(sharedBlock);
            sharedBlock.SetColor("_Color", flashColor); // ensure flashColor.a = 1 for opaque shaders
            sharedBlock.SetColor("_EmissionColor", flashColor * 0.8f); // intensity = 1 for full glow

            r.SetPropertyBlock(sharedBlock);
        }

        yield return new WaitForSeconds(flashDuration);

        // Restore per-renderer original color
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            var r = targetRenderers[i];
            if (r == null) continue;

            r.GetPropertyBlock(sharedBlock);
            sharedBlock.SetColor("_Color", originalColors[i]);
            sharedBlock.SetColor("_EmissionColor", Color.black); // turn off glow

            r.SetPropertyBlock(sharedBlock);
        }

        isFlashing = false;
    }
}
