using System.Collections;
using UnityEngine;

public class FlashOnGunChange : MonoBehaviour, IGunChangeReaction
{
    [Header("Renderers to flash")]
    [SerializeField] private Renderer[] renderers;

    [Header("Flash Settings")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.15f;

    [Header("Optional Rim Glow")]
    [SerializeField] private bool flashRimGlow = true;
    [SerializeField] private Color flashRimColor = Color.white;
    [SerializeField] private float flashRimPowerBoost = 2f;

    private const string BaseColorProp = "_BaseColor";
    private const string RimColorProp = "_RimColor";
    private const string RimPowerProp = "_RimPower";

    private MaterialPropertyBlock _block;
    private Coroutine _flashRoutine;

    void Awake()
    {
        _block = new MaterialPropertyBlock();
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        // Trigger flash when gun type changes
        if (_flashRoutine != null) StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        foreach (var r in renderers)
        {
            if (r == null) continue;

            r.GetPropertyBlock(_block);

            if (r.sharedMaterial.HasProperty(BaseColorProp))
                _block.SetColor(BaseColorProp, flashColor);

            if (flashRimGlow && r.sharedMaterial.HasProperty(RimColorProp))
                _block.SetColor(RimColorProp, flashRimColor);

            if (flashRimGlow && r.sharedMaterial.HasProperty(RimPowerProp))
                _block.SetFloat(RimPowerProp, r.sharedMaterial.GetFloat(RimPowerProp) + flashRimPowerBoost);

            r.SetPropertyBlock(_block);
        }

        yield return new WaitForSeconds(flashDuration);

        foreach (var r in renderers)
        {
            if (r == null) continue;

            r.GetPropertyBlock(_block);

            if (r.sharedMaterial.HasProperty(BaseColorProp))
                _block.SetColor(BaseColorProp, r.sharedMaterial.GetColor(BaseColorProp));

            if (flashRimGlow && r.sharedMaterial.HasProperty(RimColorProp))
                _block.SetColor(RimColorProp, r.sharedMaterial.GetColor(RimColorProp));

            if (flashRimGlow && r.sharedMaterial.HasProperty(RimPowerProp))
                _block.SetFloat(RimPowerProp, r.sharedMaterial.GetFloat(RimPowerProp));

            r.SetPropertyBlock(_block);
        }

        _flashRoutine = null;
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }
}
