using UnityEngine;

[ExecuteAlways]
public class GateDissolveReaction : MonoBehaviour, IGateValueReaction
{
    [Header("Targets")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private bool includeChildren = true;

    [Header("Shader properties")]
    [SerializeField] private string dissolveProperty = "_DissolveAmount"; // matches your shader

    [Header("Preview (Editor)")]
    [SerializeField] private bool previewInEditMode = true;
    [SerializeField] private int previewValue = 0;

    private MaterialPropertyBlock _mpb;
    private Renderer[] _renderers;
    private bool hasReceivedValue = false;
    private int maxGateValue = 1; // will be set on first call

    private void OnEnable()
    {
        _mpb = new MaterialPropertyBlock();
        CacheRenderers();
        ApplyValue(previewValue);
    }

    private void OnValidate()
    {
        if (_mpb == null) _mpb = new MaterialPropertyBlock();
        CacheRenderers();
        if (previewInEditMode) ApplyValue(previewValue);
    }

    private void CacheRenderers()
    {
        if (targetRenderer != null)
        {
            _renderers = new[] { targetRenderer };
        }
        else
        {
            _renderers = includeChildren ? GetComponentsInChildren<Renderer>(true)
                                         : GetComponents<Renderer>();
        }
    }

    public void OnGateValueChanged(int value)
    {
        if(value==0)
        {
            foreach (var dissolveRenderer in _renderers)
            {
                dissolveRenderer.gameObject.SetActive(false);
            }
        }
        if (!hasReceivedValue)
        {
            maxGateValue = Mathf.Max(1, value); // first call sets max
            hasReceivedValue = true;
        }

        ApplyValue(value);
    }

    private void ApplyValue(int value)
    {
        if (_renderers == null || _renderers.Length == 0) return;

        // Normalize: 0 = transparent, maxGateValue = opaque
        float t = Mathf.InverseLerp(0f, maxGateValue, Mathf.Clamp(value, 0, maxGateValue));

        // DissolveAmount increases with lower values
        // At maxGateValue => dissolve = 0 (opaque)
        // At 0 => dissolve = 1 (fully dissolved)
        float dissolveAmount = 1f - t;

        foreach (var r in _renderers)
        {
            if (r == null) continue;

            var mat = r.sharedMaterial;
            if (mat != null && !mat.HasProperty(dissolveProperty)) continue;

            r.GetPropertyBlock(_mpb);
            _mpb.SetFloat(dissolveProperty, dissolveAmount);
            r.SetPropertyBlock(_mpb);
        }
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying && previewInEditMode)
        {
            ApplyValue(previewValue);
        }
    }
#endif
}
