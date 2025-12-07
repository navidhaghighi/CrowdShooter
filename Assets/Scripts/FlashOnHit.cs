using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UniversalFlashOnHit : MonoBehaviour, IHitReaction, IGateHitReaction
{
    [Header("Mesh Renderers to flash")]
    [SerializeField] private List<Renderer> meshRenderers = new();

    [Header("Sprite Renderers to flash")]
    [SerializeField] private List<SpriteRenderer> spriteRenderers = new();

    [Header("TextMeshPro components to flash")]
    [SerializeField] private List<TextMeshPro> textMeshes = new();

    [Header("Flash settings")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f;

    [Header("Optional rim glow flash (MeshRenderer only)")]
    [SerializeField] private bool flashRimGlow = true;
    [SerializeField] private Color flashRimColor = Color.white;
    [SerializeField] private float flashRimPowerBoost = 2f;

    private const string BaseColorProp = "_BaseColor";
    private const string RimColorProp = "_RimColor";
    private const string RimPowerProp = "_RimPower";

    private struct MeshOriginal
    {
        public Color[] baseColors;
        public Color[] rimColors;
        public float[] rimPowers;
    }

    private struct SpriteOriginal
    {
        public Color color;
    }

    private struct TextOriginal
    {
        public Color faceColor;
    }

    private Dictionary<Renderer, MeshOriginal> meshOriginals = new();
    private Dictionary<SpriteRenderer, SpriteOriginal> spriteOriginals = new();
    private Dictionary<TextMeshPro, TextOriginal> textOriginals = new();

    private MaterialPropertyBlock block;
    private Coroutine flashRoutine;

    void Awake()
    {
        block = new MaterialPropertyBlock();

        foreach (var r in meshRenderers)
        {
            if (r == null || r.sharedMaterials == null) continue;

            int matCount = r.sharedMaterials.Length;
            var values = new MeshOriginal
            {
                baseColors = new Color[matCount],
                rimColors = new Color[matCount],
                rimPowers = new float[matCount]
            };

            for (int i = 0; i < matCount; i++)
            {
                var mat = r.sharedMaterials[i];
                values.baseColors[i] = mat.HasProperty(BaseColorProp) ? mat.GetColor(BaseColorProp) : Color.white;
                values.rimColors[i] = mat.HasProperty(RimColorProp) ? mat.GetColor(RimColorProp) : Color.white;
                values.rimPowers[i] = mat.HasProperty(RimPowerProp) ? mat.GetFloat(RimPowerProp) : 4f;
            }

            meshOriginals[r] = values;
        }

        foreach (var sr in spriteRenderers)
        {
            if (sr == null) continue;
            spriteOriginals[sr] = new SpriteOriginal { color = sr.color };
        }

        foreach (var tm in textMeshes)
        {
            if (tm == null) continue;
            textOriginals[tm] = new TextOriginal { faceColor = tm.faceColor };
        }
    }

    public void OnHit(int amount, GameObject hitObject)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // MeshRenderers
        foreach (var r in meshRenderers)
        {
            if (r == null || !meshOriginals.ContainsKey(r)) continue;

            var values = meshOriginals[r];
            int matCount = r.sharedMaterials.Length;

            for (int i = 0; i < matCount; i++)
            {
                r.GetPropertyBlock(block, i);
                block.SetColor(BaseColorProp, flashColor);
                if (flashRimGlow)
                {
                    block.SetColor(RimColorProp, flashRimColor);
                    block.SetFloat(RimPowerProp, values.rimPowers[i] + flashRimPowerBoost);
                }
                r.SetPropertyBlock(block, i);
            }
        }

        // SpriteRenderers
        foreach (var sr in spriteRenderers)
        {
            if (sr == null || !spriteOriginals.ContainsKey(sr)) continue;
            sr.color = flashColor;
        }

        // TextMeshPro
        foreach (var tm in textMeshes)
        {
            if (tm == null || !textOriginals.ContainsKey(tm)) continue;
            tm.faceColor = flashColor;
        }

        yield return new WaitForSeconds(flashDuration);

        // Restore MeshRenderers
        foreach (var r in meshRenderers)
        {
            if (r == null || !meshOriginals.ContainsKey(r)) continue;

            var values = meshOriginals[r];
            int matCount = r.sharedMaterials.Length;

            for (int i = 0; i < matCount; i++)
            {
                r.GetPropertyBlock(block, i);
                block.SetColor(BaseColorProp, values.baseColors[i]);
                if (flashRimGlow)
                {
                    block.SetColor(RimColorProp, values.rimColors[i]);
                    block.SetFloat(RimPowerProp, values.rimPowers[i]);
                }
                r.SetPropertyBlock(block, i);
            }
        }

        // Restore SpriteRenderers
        foreach (var sr in spriteRenderers)
        {
            if (sr == null || !spriteOriginals.ContainsKey(sr)) continue;
            sr.color = spriteOriginals[sr].color;
        }

        // Restore TextMeshPro
        foreach (var tm in textMeshes)
        {
            if (tm == null || !textOriginals.ContainsKey(tm)) continue;
            tm.faceColor = textOriginals[tm].faceColor;
        }

        flashRoutine = null;
    }

    [ContextMenu("Test Flash")]
    public void TestFlash()
    {
        OnHit(0, null);
    }
}
