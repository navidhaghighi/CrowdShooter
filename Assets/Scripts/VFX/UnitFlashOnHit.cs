using UnityEngine;
using System.Collections;

public class UnitFlashOnHit : MonoBehaviour, IHitReaction
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    private MaterialPropertyBlock propBlock;
    private Color originalBaseColor;

    private void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();
        propBlock = new MaterialPropertyBlock();

        // Cache the original base color from the shared material asset
        Material mat = targetRenderer.sharedMaterial;
        if (mat != null && mat.HasProperty("_BaseColor"))
            originalBaseColor = mat.GetColor("_BaseColor");
        else
            originalBaseColor = Color.white;
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        Flash();
    }
    [ContextMenu("Flash")]
    public void Flash()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // Apply flash color
        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor("_BaseColor", flashColor);
        targetRenderer.SetPropertyBlock(propBlock);

        yield return new WaitForSeconds(flashDuration);

        // Restore original color
        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor("_BaseColor", originalBaseColor);
        targetRenderer.SetPropertyBlock(propBlock);
    }

    [ContextMenu("Test Flash")]
    private void TestFlash()
    {

        if (targetRenderer == null) return;
        targetRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor("_BaseColor", flashColor);
        targetRenderer.SetPropertyBlock(propBlock);
    }
}
