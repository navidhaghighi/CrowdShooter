using System.Collections;
using UnityEngine;

public class GateGlowOnHitVFX : MonoBehaviour, IGateHitReaction
{
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private float glowDuration = 0.2f;
    [SerializeField] private float glowIntensity = 3f;

    private Coroutine glowRoutine;
    private GateValueColorResponder colorResponder;

    private void Awake()
    {
        colorResponder = GetComponent<GateValueColorResponder>();
    }

    public void OnGateHit(Gate gate,Vector3 hitPoint,Vector3 normal)
    {
        if (glowRoutine != null) StopCoroutine(glowRoutine);
        glowRoutine = StartCoroutine(GlowPulse());
    }

    IEnumerator GlowPulse()
    {
        Color gateColor = colorResponder != null ? colorResponder.CurrentGateColor : Color.white;

        foreach (var r in renderers)
        {
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            block.SetColor("_EmissionColor", gateColor * glowIntensity);
            r.SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(glowDuration);

        foreach (var r in renderers)
        {
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            block.SetColor("_EmissionColor", Color.black); // reset glow
            r.SetPropertyBlock(block);
        }
    }
}
