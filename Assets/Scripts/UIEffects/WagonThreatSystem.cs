using UnityEngine;
using UnityEngine.UI;

public class WagonThreatSystem : MonoBehaviour, IBombReaction, IGateHitReaction
{
    [Header("Bomb Flash Settings")]
    public Color bombFlashColor = Color.red;
    public float bombFlashDuration = 0.2f;
    private float[] bombFlashTimers;

    [Header("Health Simulation")]
    [Range(0f, 1f)]
    public float wagonHealth = 1f;

    [Header("Bomb References")]
    public Image[] bombImages;
    public Image[] fuseGlows;

    [Header("Skull Reference")]
    public Image skullImage;

    [Header("Health Bar References")]
    public Image[] healthSquares;

    [Header("Colors")]
    public Color bombBaseColor = Color.black;
    public Color glowColor = Color.red;
    public Color healthFilledColor = Color.red;
    public Color healthEmptyColor = Color.gray;
    public Color skullBaseColor = Color.white;
    public Color skullCriticalColor = Color.red;

    [Header("Animation Settings")]
    public float baseBobHeight = 0.05f;
    public float baseBobSpeed = 1f;
    public float baseGlowPulseSpeed = 2f;

    private Vector3[] bombStartPositions;

    void Start()
    {
        bombFlashTimers = new float[bombImages.Length];
        bombStartPositions = new Vector3[bombImages.Length];

        for (int i = 0; i < bombImages.Length; i++)
        {
            if (bombImages[i])
                bombStartPositions[i] = bombImages[i].transform.localPosition;
        }
    }

    void Update()
    {
        float escalation = 1f - wagonHealth;

        // Bomb visuals
        for (int i = 0; i < bombImages.Length; i++)
        {
            if (bombImages[i])
            {
                float bobHeight = baseBobHeight + escalation * 0.15f;
                float bobSpeed = baseBobSpeed + escalation * 3f;
                float newY = bombStartPositions[i].y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
                bombImages[i].transform.localPosition = new Vector3(
                    bombStartPositions[i].x,
                    newY,
                    bombStartPositions[i].z
                );

                // Flash logic
                Color baseColor = Color.Lerp(bombBaseColor, glowColor, escalation);
                if (bombFlashTimers[i] > 0f)
                {
                    bombFlashTimers[i] -= Time.deltaTime;
                    float flashT = Mathf.Clamp01(bombFlashTimers[i] / bombFlashDuration);
                    baseColor = Color.Lerp(bombFlashColor, baseColor, flashT);
                }

                bombImages[i].color = baseColor;
            }

            if (i < fuseGlows.Length && fuseGlows[i])
            {
                float pulseSpeed = baseGlowPulseSpeed + escalation * 4f;
                float alpha = Mathf.Lerp(0.2f, 1f, Mathf.PingPong(Time.time * pulseSpeed, 1f));
                Color c = glowColor;
                c.a = alpha;
                fuseGlows[i].color = c;
            }
        }

        // Skull pulse
        if (skullImage)
        {
            if (wagonHealth < 0.3f)
            {
                float pulse = Mathf.PingPong(Time.time * 4f, 1f);
                skullImage.color = Color.Lerp(skullBaseColor, skullCriticalColor, pulse);
            }
            else
            {
                skullImage.color = skullBaseColor;
            }
        }

        // Health bar
        int totalSquares = healthSquares.Length;
        int filledSquares = Mathf.RoundToInt(wagonHealth * totalSquares);
        for (int i = 0; i < totalSquares; i++)
        {
            healthSquares[i].color = i < filledSquares ? healthFilledColor : healthEmptyColor;
        }
    }

    // --- IBombReaction Implementation ---
    public void OnExplode(GameObject bomb)
    {
        wagonHealth = 0f;
        TriggerBombFlash();
        Debug.Log("Wagon exploded! Health set to 0.");

        // Notify death reactions
        foreach (var reaction in GetComponents<IDeathReaction>())
            reaction.OnDeath();
    }

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        wagonHealth = Mathf.Clamp01(wagonHealth - 0.2f);
        TriggerBombFlash();
        Debug.Log($"Countdown started: fuseTime={fuseTime}, explosionRadius={explosionRadius}");
    }

    public void OnCountdownUpdate(float progress)
    {
        wagonHealth = Mathf.Clamp01(1f - progress);
    }

    // --- IGateHitReaction Implementation ---
    public void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 normal)
    {
        wagonHealth = Mathf.Clamp01(wagonHealth - 0.1f);
        TriggerBombFlash();
        Debug.Log($"Gate hit: {gate.name}. Health reduced.");
    }

    void TriggerBombFlash()
    {
        for (int i = 0; i < bombFlashTimers.Length; i++)
            bombFlashTimers[i] = bombFlashDuration;
    }
}
