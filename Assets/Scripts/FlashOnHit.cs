using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashOnHit : MonoBehaviour, IHitReaction, IGateHitReaction
{
    [Header("Renderers to flash")]
    [SerializeField] private List<Renderer> renderers = new List<Renderer>();

    [Header("Flash settings")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Optional rim glow flash")]
    [SerializeField] private bool flashRimGlow = true;
    [SerializeField] private Color flashRimColor = Color.white;
    [SerializeField] private float flashRimPowerBoost = 2f;

    private const string BaseColorProp = "_BaseColor";
    private const string RimColorProp = "_RimColor";
    private const string RimPowerProp = "_RimPower";

    private struct OriginalValues
    {
        public Color baseColor;
        public Color rimColor;
        public float rimPower;
    }

    private Dictionary<Renderer, OriginalValues> originalValues = new();
    private MaterialPropertyBlock block;
    private Coroutine flashRoutine;

    void Awake()
    {
        block = new MaterialPropertyBlock();

        if (renderers.Count == 0)
        {
            var r = GetComponent<Renderer>();
            if (r != null) renderers.Add(r);
        }

        foreach (var r in renderers)
        {
            if (r == null || r.sharedMaterial == null) continue;

            var mat = r.sharedMaterial;
            var values = new OriginalValues
            {
                baseColor = mat.HasProperty(BaseColorProp) ? mat.GetColor(BaseColorProp) : Color.white,
                rimColor = mat.HasProperty(RimColorProp) ? mat.GetColor(RimColorProp) : Color.white,
                rimPower = mat.HasProperty(RimPowerProp) ? mat.GetFloat(RimPowerProp) : 4f
            };

            originalValues[r] = values;
        }
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    public void OnGateHit(Gate gate)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        foreach (var r in renderers)
        {
            if (r == null || !originalValues.ContainsKey(r)) continue;

            var values = originalValues[r];
            r.GetPropertyBlock(block);

            block.SetColor(BaseColorProp, flashColor);
            if (flashRimGlow)
            {
                block.SetColor(RimColorProp, flashRimColor);
                block.SetFloat(RimPowerProp, values.rimPower + flashRimPowerBoost);
            }

            r.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (var r in renderers)
        {
            if (r == null || !originalValues.ContainsKey(r)) continue;

            var values = originalValues[r];
            r.GetPropertyBlock(block);

            block.SetColor(BaseColorProp, values.baseColor);
            if (flashRimGlow)
            {
                block.SetColor(RimColorProp, values.rimColor);
                block.SetFloat(RimPowerProp, values.rimPower);
            }

            r.SetPropertyBlock(block);
        }

        flashRoutine = null;
    }
}
