using UnityEngine;

[ExecuteAlways] // Runs in edit mode and play mode
[RequireComponent(typeof(Renderer))]
public class EdgeTilingSetter : MonoBehaviour
{
    [Header("Tiling Settings")]
    [Tooltip("Length of the edge in world units (X axis).")]
    public float edgeLength = 1f;

    [Tooltip("Vertical tiling factor (usually 1).")]
    public float verticalTiling = 1f;

    [Header("Offset Settings")]
    [Tooltip("Horizontal offset (0 = left, 1 = right).")]
    [Range(0f, 1f)]
    public float horizontalOffset = 0f;

    [Tooltip("Vertical offset (0 = bottom, 1 = top).")]
    [Range(0f, 1f)]
    public float verticalOffset = 0f;

    [Tooltip("Force material instance so each quad can have unique tiling.")]
    public bool overrideMaterialInstance = true;

    private Renderer rend;

    void OnEnable()
    {
        ApplyTiling();
    }

    void OnValidate()
    {
        ApplyTiling();
    }

    void ApplyTiling()
    {
        if (rend == null) rend = GetComponent<Renderer>();
        if (rend == null || rend.sharedMaterial == null) return;

        // Create a unique material instance if requested
        Material mat = overrideMaterialInstance ? rend.material : rend.sharedMaterial;

        // Apply tiling
        mat.mainTextureScale = new Vector2(edgeLength, verticalTiling);

        // Apply offset
        mat.mainTextureOffset = new Vector2(horizontalOffset, verticalOffset);
    }
}