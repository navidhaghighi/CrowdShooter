using System.Collections;
using UnityEngine;

public class FlashOnHit : MonoBehaviour, IHitReaction
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    private MaterialPropertyBlock block;
    private Color originalColor;
    private bool isFlashing;

    void Awake()
    {
        if (!targetRenderer) targetRenderer = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        targetRenderer.GetPropertyBlock(block);
        originalColor = block.GetColor("_Color");
    }

    public void OnHit(int amount,GameObject hitObject)
    {
        if (!isFlashing) StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        isFlashing = true;
        block.SetColor("_Color", flashColor);
        targetRenderer.SetPropertyBlock(block);
        yield return new WaitForSeconds(flashDuration);
        block.SetColor("_Color", originalColor);
        targetRenderer.SetPropertyBlock(block);
        isFlashing = false;
    }
}
