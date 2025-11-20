using System.Collections;
using UnityEngine;

public class BulletTrail : MonoBehaviour
{
    [Header("Motion Settings")]
    public float speed = 100f;
    public float fadeDuration = 0.2f;
    public float trailWidthStart = 0.2f;
    public float trailWidthEnd = 0f;

    [Header("Glow Settings")]
    [SerializeField] private Color trailColor = Color.cyan; // default
    public float emissionIntensity = 2f;

    private TrailRenderer trail;
    private Material trailMaterial;
    private Coroutine fadeRoutine;

    void Awake()
    {
        trail = GetComponent<TrailRenderer>();
        trailMaterial = trail.material;

        ApplyTrailAppearance(trailColor);
    }

    /// <summary>
    /// Called externally to override trail color per gun type.
    /// </summary>
    public void SetTrailColor(Color newColor)
    {
        trailColor = newColor;
        ApplyTrailAppearance(trailColor);
    }

    private void ApplyTrailAppearance(Color c)
    {
        trail.startWidth = trailWidthStart;
        trail.endWidth = trailWidthEnd;
        trail.time = fadeDuration;
        trail.colorGradient = CreateGradient(c);
        trailMaterial.SetColor("_EmissionColor", c * emissionIntensity);
    }

    public void Play(Vector3 start, float distanceZ, Color overrideColor)
    {
        // ✅ Update color dynamically before playing
        SetTrailColor(overrideColor);

        transform.position = start;
        Vector3 end = start + Vector3.forward * distanceZ;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(AnimateTrail(start, end));
    }

    IEnumerator AnimateTrail(Vector3 start, Vector3 end)
    {
        float elapsed = 0f;
        float travelTime = Vector3.Distance(start, end) / speed;

        while (elapsed < travelTime)
        {
            float t = elapsed / travelTime;
            float z = Mathf.Lerp(start.z, end.z, t);
            transform.position = new Vector3(start.x, start.y, z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = end;
        StartCoroutine(FadeOutGlow());
    }

    IEnumerator FadeOutGlow()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            float intensity = Mathf.Lerp(emissionIntensity, 0f, t);
            trailMaterial.SetColor("_EmissionColor", trailColor * intensity);
            elapsed += Time.deltaTime;
            yield return null;
        }

        trailMaterial.SetColor("_EmissionColor", trailColor * emissionIntensity); // Reset for reuse
        gameObject.SetActive(false);
    }

    Gradient CreateGradient(Color c)
    {
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(c, 0f),
                new GradientColorKey(new Color(c.r, c.g, c.b, 0f), 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        return g;
    }
}
