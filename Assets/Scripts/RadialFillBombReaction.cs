using UnityEngine;

public class RadialFillBombReaction : MonoBehaviour, IBombReaction
{
    [Header("References")]
    [SerializeField] private Renderer radialRenderer; // assign the quad/disc mesh renderer
    [SerializeField] private Transform billboardTarget; // optional: camera-facing

    [Header("Gradient Settings")]
    [SerializeField] private Material radialMaterial; // material using Custom/RadialGradient shader
    [SerializeField] private Color startColor = Color.white;
    [SerializeField] private Color endColor = new Color(1f, 0.3f, 0.1f); // stylized red-orange
    [SerializeField] private Color explodeFlashColor = Color.yellow;

    [Header("Explosion Visual Settings")]
    [SerializeField] private float shockwaveDuration = 0.5f;
    [SerializeField] private float shockwaveScaleFactor = 1.3f;

    private float fuseTime;
    private float countdownTimer;
    private bool isCountingDown;
    private float explosionRadius = 1f;
    private bool isExploding;
    private float explosionTimer;

    private void Start()
    {
        if (radialMaterial != null)
        {
            radialMaterial.SetColor("_InnerColor", startColor);
            radialMaterial.SetColor("_OuterColor", endColor);
            radialMaterial.SetFloat("_Radius", 0.5f);
            radialMaterial.SetFloat("_Alpha", 0f); // invisible until countdown starts
        }

        if (radialRenderer != null)
        {
            radialRenderer.gameObject.SetActive(false);
        }
    }

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        this.fuseTime = fuseTime;
        countdownTimer = 0f;
        isCountingDown = true;
        this.explosionRadius = explosionRadius;

        if (radialRenderer != null)
        {
            radialRenderer.gameObject.SetActive(true);

            float diameter = explosionRadius * 2f;
            radialRenderer.transform.localScale = new Vector3(diameter, 0.01f, diameter);
        }

        if (radialMaterial != null)
        {
            radialMaterial.SetFloat("_Alpha", 1f);
            radialMaterial.SetFloat("_Radius", 0.5f);
        }
    }

    void Update()
    {
        if (isCountingDown && fuseTime > 0f)
        {
            countdownTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(countdownTimer / fuseTime);
            OnCountdownUpdate(progress);

            if (progress >= 1f)
                isCountingDown = false;
        }

        if (isExploding)
        {
            explosionTimer += Time.deltaTime;
            float t = explosionTimer / shockwaveDuration;

            // Expand shockwave
            float diameter = explosionRadius * 2f;
            float scale = Mathf.Lerp(diameter, diameter * shockwaveScaleFactor, t);
            radialRenderer.transform.localScale = new Vector3(scale, 0.01f, scale);

            // Flash color fade
            Color flash = Color.Lerp(explodeFlashColor, endColor, t);
            radialMaterial.SetColor("_InnerColor", flash);

            // Fade alpha
            float alpha = Mathf.Lerp(1f, 0f, t);
            radialMaterial.SetFloat("_Alpha", alpha);

            if (t >= 1f)
            {
                isExploding = false;
                radialRenderer.gameObject.SetActive(false);
            }
        }

        // Billboard logic
        if (billboardTarget != null && Camera.main != null)
        {
            billboardTarget.forward = Camera.main.transform.forward;
        }
    }

    public void OnCountdownUpdate(float progress)
    {
        if (radialMaterial == null) return;

        Color inner = Color.Lerp(startColor, endColor, progress);
        radialMaterial.SetColor("_InnerColor", inner);
        radialMaterial.SetColor("_OuterColor", endColor);

        float radius = Mathf.Lerp(1f, 0.1f, progress);
        radialMaterial.SetFloat("_Radius", radius);

        radialMaterial.SetFloat("_Alpha", 1f);
    }

    public void OnExplode(GameObject bomb)
    {
        if (radialRenderer != null)
        {
            radialRenderer.gameObject.SetActive(true);
        }

        if (radialMaterial != null)
        {
            radialMaterial.SetFloat("_Alpha", 1f);
            radialMaterial.SetColor("_InnerColor", explodeFlashColor);
        }

        // Trigger shockwave animation
        isExploding = true;
        explosionTimer = 0f;

        // Optional: destroy after FX completes
        Destroy(gameObject, shockwaveDuration + 0.5f);
    }
}
