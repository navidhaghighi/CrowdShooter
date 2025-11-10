using System.Collections;
using UnityEngine;

public class BombWagonFlash : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    private MaterialPropertyBlock block;
    private Color originalColor;
    private bool isFlashing;

    void Awake()
    {
        block = new MaterialPropertyBlock();

        // Assume all renderers share the same original color
        if (targetRenderers != null && targetRenderers.Length > 0)
        {
            targetRenderers[0].GetPropertyBlock(block);
            originalColor = block.GetColor("_Color");
        }
    }

    public void OnGateHit(Gate gate)
    {
        if (!isFlashing) StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        isFlashing = true;

        foreach (var renderer in targetRenderers)
        {
            if (renderer == null) continue;
            block.SetColor("_Color", flashColor);
            renderer.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (var renderer in targetRenderers)
        {
            if (renderer == null) continue;
            block.SetColor("_Color", originalColor);
            renderer.SetPropertyBlock(block);
        }

        isFlashing = false;
    }
}
