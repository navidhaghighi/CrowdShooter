using UnityEngine;
using System.Collections;

public class StylizedExplosionFX : MonoBehaviour, IBombReaction
{
    [Header("Mesh References")]
    [SerializeField] private Renderer innerDisc;

    [Header("Outer Ring Particles")]
    [SerializeField] private ParticleSystem[] outerRingParticles;

    [Header("UI Radius Indicator")]
    [SerializeField] private SpriteRenderer radiusIndicator;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private Color baseColor = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField] private float flashSpeed = 4f;

    private Material innerMat;

    private float countdownDuration;
    private float explosionRadius;
    private float countdownTimer;
    private bool isCountingDown;
    private bool isExploding;
    private float explosionTimer;

    // Stylized settings
    private readonly Color innerStartColor = new Color(1f, 1f, 0.8f);
    private readonly Color innerEndColor = new Color(1f, 0.4f, 0.1f);
    private const float innerSoftness = 0.08f;
    private const float shockwaveDuration = 0.5f;

    void Awake()
    {
        if (innerDisc != null) innerMat = innerDisc.material;

        if (innerMat != null)
        {
            innerMat.SetFloat("_Alpha", 0f);
            innerMat.SetFloat("_Radius", 1f);
            innerMat.SetFloat("_Softness", innerSoftness);
            innerMat.SetColor("_InnerColor", innerStartColor);
            innerMat.SetColor("_OuterColor", innerEndColor);
            innerMat.SetFloat("_RimBoost", 1f);
        }

        if (radiusIndicator != null && radiusIndicator.sprite != null)
        {
            float spriteWorldSize = radiusIndicator.sprite.bounds.size.x;
            float scaleFactor = (explosionRadius * 2f) / spriteWorldSize;
            radiusIndicator.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);
            radiusIndicator.enabled = false;
        }

        if (outerRingParticles != null)
        {
            foreach (var ps in outerRingParticles)
            {
                if (ps != null) ps.gameObject.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (isCountingDown && innerMat != null)
        {
            countdownTimer += Time.deltaTime;
            float p = Mathf.Clamp01(countdownTimer / countdownDuration);

            innerDisc.transform.localScale = new Vector3(0.2f, 0.01f, 0.2f);

            float pulse = 0.3f + 0.2f * Mathf.Sin(Time.time * 6f);
            innerMat.SetFloat("_Alpha", pulse);

            Color inner = Color.Lerp(innerStartColor, innerEndColor, p);
            innerMat.SetColor("_InnerColor", inner);
            innerMat.SetColor("_OuterColor", innerEndColor);

            if (radiusIndicator != null)
            {
                float t = Mathf.PingPong(Time.time * flashSpeed, 1f);
                radiusIndicator.color = Color.Lerp(baseColor, flashColor, t);
            }

            if (p >= 1f)
            {
                isCountingDown = false;
                if (radiusIndicator != null)
                {
                    radiusIndicator.enabled = false;
                    radiusIndicator.color = baseColor;
                }
                TriggerExplosion();
            }
        }

        if (isExploding)
        {
            explosionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(explosionTimer / shockwaveDuration);

            float baseDiameter = explosionRadius * 2f;

            if (innerMat != null)
            {
                float grow = Mathf.Lerp(0.2f, baseDiameter, t);
                innerDisc.transform.localScale = new Vector3(grow, 0.01f, grow);
                innerMat.SetFloat("_Alpha", Mathf.Lerp(0.6f, 0f, t));
            }

            if (t >= 1f)
            {
                isExploding = false;
                innerDisc.gameObject.SetActive(false);
            }
        }
    }

    public void OnCountdownStart(float fuseTime, float radius)
    {
        countdownDuration = fuseTime;
        explosionRadius = radius;
        countdownTimer = 0f;
        isCountingDown = true;

        if (innerDisc != null)
        {
            innerDisc.gameObject.SetActive(true);
            innerDisc.transform.localScale = new Vector3(0.2f, 0.01f, 0.2f);
            innerMat.SetFloat("_Alpha", 0.3f);
            innerMat.SetFloat("_Radius", 1f);
            innerMat.SetFloat("_Softness", innerSoftness);
            innerMat.SetColor("_InnerColor", innerStartColor);
            innerMat.SetColor("_OuterColor", innerEndColor);
        }

        if (radiusIndicator != null)
        {
            radiusIndicator.enabled = true;
            radiusIndicator.color = baseColor;
        }
    }

    public void OnExplode(GameObject bomb)
    {
        TriggerExplosion();
    }

    private void TriggerExplosion()
    {
        isExploding = true;
        explosionTimer = 0f;

        if (outerRingParticles != null)
        {
            foreach (var ps in outerRingParticles)
            {
                if (ps != null)
                {
                    ps.gameObject.SetActive(true);
                    ps.Play();
                }
            }
        }

        if (innerDisc != null)
        {
            innerDisc.gameObject.SetActive(true);
            innerDisc.transform.localScale = new Vector3(0.2f, 0.01f, 0.2f);
            innerMat.SetFloat("_Alpha", 0.6f);
        }
    }

    public void OnCountdownUpdate(float progress) { }

    public void OnExplosionFeedback(ExplosionFeedbackData data)
    {
        explosionRadius = data.explosionRadius;
        OnCountdownStart(4, data.explosionRadius);
    }
}
