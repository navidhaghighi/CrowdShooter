using UnityEngine;
using System.Collections;

public class DissolveDeathFX : MonoBehaviour, IDeathReaction
{
    [SerializeField] private SkinnedMeshRenderer skinnedRenderer;

    // Debug slider to test in Inspector (only active in Editor)
    [SerializeField, Range(0f, 1f)] private float debugDissolve;
    [SerializeField] private bool debugMode = false;

    private MaterialPropertyBlock mpb;

    void Awake()
    {
        if (skinnedRenderer == null)
            skinnedRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        mpb = new MaterialPropertyBlock();
    }

    void Update()
    {
        // Only apply dissolve continuously if debug mode is enabled
        if (debugMode)
        {
            ApplyDissolve(debugDissolve);
        }
    }

    public void TriggerDissolve(float duration = 0.3f)
    {
        StopAllCoroutines();
        StartCoroutine(DissolveRoutine(duration));
    }

    private IEnumerator DissolveRoutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            ApplyDissolve(t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        ApplyDissolve(1f);

        // Optional: disable after dissolve completes
        gameObject.SetActive(false);
    }

    private void ApplyDissolve(float amount)
    {
        mpb.Clear();
        mpb.SetFloat("_DissolveAmount", amount);

        // Apply to all sub-mesh materials
        for (int i = 0; i < skinnedRenderer.sharedMaterials.Length; i++)
        {
            skinnedRenderer.SetPropertyBlock(mpb, i);
        }
    }

    public void OnDeath()
    {
        TriggerDissolve(1f);
    }
}
