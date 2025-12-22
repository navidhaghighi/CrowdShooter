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
    [SerializeField] private Color trailColor = Color.cyan;
    public float emissionIntensity = 2f;

    private TrailRenderer trail;
    private Material trailMaterial;
    private SpriteRenderer spriteRenderer;
    private Coroutine fadeRoutine;

    void Awake()
    {
        trail = GetComponent<TrailRenderer>();
        trailMaterial = trail.material;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetTrailAppearance(Color newColor, Sprite newSprite)
    {
        trailColor = newColor;
        ApplyTrailAppearance(trailColor, newSprite);
    }

    private void ApplyTrailAppearance(Color c, Sprite sprite)
    {
        trail.startWidth = trailWidthStart;
        trail.endWidth = trailWidthEnd;
        trail.time = fadeDuration;
        trail.colorGradient = CreateGradient(c);

        if (sprite != null)
        {
            trailMaterial.mainTexture = sprite.texture;
        }

        trailMaterial.SetColor("_EmissionColor", c * emissionIntensity);
    }

    public void Play(Vector3 start, Vector3 direction, float distance, Color color, Sprite sprite)
    {
        transform.position = start;
        transform.rotation = Quaternion.LookRotation(direction);
        transform.localScale = Vector3.one;

        trail.Clear();
        trail.startColor = color;
        trail.endColor = color;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
        }

        ApplyTrailAppearance(color, sprite);

        // ✅ Actually start moving the trail
        Vector3 end = start + direction.normalized * distance;
        StartCoroutine(AnimateTrail(start, end));
    }

    IEnumerator AnimateTrail(Vector3 start, Vector3 end)
    {
        float elapsed = 0f;
        float travelTime = Vector3.Distance(start, end) / speed;

        while (elapsed < travelTime)
        {
            float t = elapsed / travelTime;
            transform.position = Vector3.Lerp(start, end, t);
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

        trailMaterial.SetColor("_EmissionColor", trailColor * emissionIntensity);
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