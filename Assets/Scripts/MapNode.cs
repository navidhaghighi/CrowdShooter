using UnityEngine;

public class MapNode : MonoBehaviour
{
    public LevelData levelData;

    [Header("Visuals")]
    [SerializeField] private GameObject glowEffect;           // Optional FX object
    [SerializeField] private MonoBehaviour starRotator;       // Reference to StarRotator script
    [SerializeField] private MonoBehaviour starPulser;        // Reference to StarPulser script

    [Header("Renderers")]
    [SerializeField] private Renderer starRenderer;           // Renderer for the star mesh
    [SerializeField] private Renderer pedestalRenderer;       // Renderer for the pedestal mesh

    [Header("Materials")]
    [SerializeField] private Material currentMaterial;        // Bright gold
    [SerializeField] private Material passedMaterial;         // Soft gold
    [SerializeField] private Material lockedMaterial;         // Gray

    private BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();

        if (glowEffect != null)
            glowEffect.SetActive(false);

        if (starRotator != null)
            starRotator.enabled = false;

        if (starPulser != null)
            starPulser.enabled = false;

        ApplyMaterial(lockedMaterial); // Default to locked visuals
    }

    public void OnClick()
    {
        GameStateManager.Instance.SelectZone(levelData);
        MapUI.Instance.ShowNodeInfo(levelData.levelName,(int) levelData.GetEnemyStrength());
    }

    public void DisableCollider()
    {
        if (boxCollider != null)
            boxCollider.enabled = false;
    }

    public void SetAsCurrentLevel()
    {
        if (glowEffect != null)
            glowEffect.SetActive(true);

        if (starRotator != null)
            starRotator.enabled = true;

        if (starPulser != null)
            starPulser.enabled = true;

        ApplyMaterial(currentMaterial);
    }

    public void SetAsPassedLevel()
    {
        if (glowEffect != null)
            glowEffect.SetActive(false);

        if (starRotator != null)
            starRotator.enabled = true;

        if (starPulser != null)
            starPulser.enabled = false;

        ApplyMaterial(passedMaterial);
    }

    public void SetAsLockedLevel()
    {
        if (glowEffect != null)
            glowEffect.SetActive(false);

        if (starRotator != null)
            starRotator.enabled = false;

        if (starPulser != null)
            starPulser.enabled = false;

        ApplyMaterial(lockedMaterial);
    }

    private void ApplyMaterial(Material mat)
    {
        if (starRenderer != null && mat != null)
            starRenderer.material = mat;

        if (pedestalRenderer != null && mat != null)
            pedestalRenderer.material = mat;
    }
}
