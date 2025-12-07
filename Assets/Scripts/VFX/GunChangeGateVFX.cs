using System.Collections;
using UnityEngine;

public class GunChangeGateVFX : MonoBehaviour,IGateHitReaction
{
    [SerializeField] private Renderer gateRenderer;
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private float flashIntensity = 3f;
    [SerializeField] private float flashDuration = 0.2f;

    private Material gateMaterial;
    private Coroutine flashRoutine;

    void Awake()
    {
        gateMaterial = gateRenderer.material;
    }

    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashEmission());

        if (hitParticles != null)
            hitParticles.Play();

        // Scale punch
        StartCoroutine(PunchScale());
    }

    IEnumerator FlashEmission()
    {
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            float t = elapsed / flashDuration;
            float intensity = Mathf.Lerp(flashIntensity, 1f, t);
            gateMaterial.SetFloat("_EmissionIntensity", intensity);
            elapsed += Time.deltaTime;
            yield return null;
        }
        gateMaterial.SetFloat("_EmissionIntensity", 1f);
    }

    IEnumerator PunchScale()
    {
        Vector3 original = transform.localScale;
        Vector3 target = original * 1.2f;
        float elapsed = 0f;
        while (elapsed < 0.1f)
        {
            transform.localScale = Vector3.Lerp(original, target, elapsed / 0.1f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = original;
    }
}
