using UnityEngine;

public class StylizedExplosionFX : MonoBehaviour, IBombReaction
{
    [Header("Mesh References")]
    [SerializeField] private Renderer innerDisc;
    [SerializeField] private Renderer outerRing;

    private Material innerMat;
    private Material outerMat;

    private float countdownDuration;
    private float explosionRadius;
    private float countdownTimer;
    private bool isCountingDown;
    private bool isExploding;
    private float explosionTimer;

    // Stylized settings (hardcoded or tweak via method if needed)
    private readonly Color innerStartColor = new Color(1f, 1f, 0.8f);
    private readonly Color innerEndColor = new Color(1f, 0.4f, 0.1f);
    private readonly Color shockwaveColor = new Color(1f, 0.6f, 0.2f, 1f);
    private const float innerStartRadius = 1.0f;
    private const float innerEndRadius = 0.15f;
    private const float innerSoftness = 0.08f;
    private const float shockwaveDuration = 0.5f;
    private const float shockwaveScaleFactor = 1.4f;

    void Awake()
    {
        if (innerDisc != null) innerMat = innerDisc.material;
        if (outerRing != null) outerMat = outerRing.material;

        if (innerMat != null)
        {
            innerMat.SetFloat("_Alpha", 0f);
            innerMat.SetFloat("_Radius", innerStartRadius);
            innerMat.SetFloat("_Softness", innerSoftness);
            innerMat.SetColor("_InnerColor", innerStartColor);
            innerMat.SetColor("_OuterColor", innerEndColor);
            innerMat.SetFloat("_RimBoost", 1f);
        }

        if (outerRing != null)
            outerRing.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isCountingDown && innerMat != null)
        {
            countdownTimer += Time.deltaTime;
            float p = Mathf.Clamp01(countdownTimer / countdownDuration);

            float r = Mathf.Lerp(innerStartRadius, innerEndRadius, p);
            innerMat.SetFloat("_Radius", r);

            float pulse = 0.8f + 0.2f * Mathf.Sin(Time.time * 6f);
            innerMat.SetFloat("_Alpha", pulse);

            Color inner = Color.Lerp(innerStartColor, innerEndColor, p);
            innerMat.SetColor("_InnerColor", inner);
            innerMat.SetColor("_OuterColor", innerEndColor);

            float scalePulse = 1f + 0.025f * Mathf.Sin(Time.time * 8f);
            float baseDiameter = explosionRadius * 2f;
            innerDisc.transform.localScale = new Vector3(baseDiameter * scalePulse, 0.01f, baseDiameter * scalePulse);

            if (p >= 1f)
            {
                isCountingDown = false;
                TriggerExplosion();
            }
        }

        if (isExploding && outerMat != null)
        {
            explosionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(explosionTimer / shockwaveDuration);

            float baseDiameter = explosionRadius * 2f;
            float s = Mathf.Lerp(baseDiameter, baseDiameter * shockwaveScaleFactor, t);
            outerRing.transform.localScale = new Vector3(s, 0.01f, s);

            Color c = shockwaveColor;
            c.a = Mathf.Lerp(1f, 0f, t);
            outerMat.color = c;

            if (innerMat != null)
                innerMat.SetFloat("_Alpha", Mathf.Lerp(1f, 0f, t));

            if (t >= 1f)
            {
                isExploding = false;
                outerRing.gameObject.SetActive(false);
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

        float diameter = radius * 2f;
        if (innerDisc != null)
        {
            innerDisc.gameObject.SetActive(true);
            innerDisc.transform.localScale = new Vector3(diameter, 0.01f, diameter);
            innerMat.SetFloat("_Alpha", 1f);
            innerMat.SetFloat("_Radius", innerStartRadius);
            innerMat.SetFloat("_Softness", innerSoftness);
            innerMat.SetColor("_InnerColor", innerStartColor);
            innerMat.SetColor("_OuterColor", innerEndColor);
        }

        if (outerRing != null)
        {
            outerRing.gameObject.SetActive(false);
            outerRing.transform.localScale = new Vector3(diameter, 0.01f, diameter);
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

        if (outerRing != null)
        {
            outerRing.gameObject.SetActive(true);
            float diameter = explosionRadius * 2f;
            outerRing.transform.localScale = new Vector3(diameter, 0.01f, diameter);
            outerMat.color = shockwaveColor;
        }
    }

    public void OnCountdownUpdate(float progress)
    {
    }
}
