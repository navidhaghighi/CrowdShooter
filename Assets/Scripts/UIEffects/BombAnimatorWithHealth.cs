using UnityEngine;
using UnityEngine.UI;

public class BombAnimatorWithHealth : MonoBehaviour
{
    [Header("References")]
    public Image bombImage;     // The bomb sprite
    public Image fuseGlow;      // The fuse glow sprite

    [Header("Health Simulation")]
    [Range(0f, 1f)]
    public float wagonHealth = 1f;
    // 1 = full health (calm), 0 = destroyed (frantic)

    [Header("Appearance Settings")]
    public Color bombBaseColor = Color.black; // Base bomb color
    public Color glowColor = Color.red;       // Glow color you assign in Inspector

    [Header("Bobbing Settings")]
    public float baseBobHeight = 0.05f;
    public float baseBobSpeed = 1f;

    [Header("Glow Settings")]
    public float baseGlowPulseSpeed = 2f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float escalation = 1f - wagonHealth;

        // Bobbing motion
        float bobHeight = baseBobHeight + escalation * 0.15f;
        float bobSpeed = baseBobSpeed + escalation * 3f;
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        // Fuse glow pulsing
        if (fuseGlow)
        {
            float pulseSpeed = baseGlowPulseSpeed + escalation * 4f;
            float alpha = Mathf.Lerp(0.2f, 1f, Mathf.PingPong(Time.time * pulseSpeed, 1f));
            Color c = glowColor; // <-- now uses your Inspector color
            c.a = alpha;
            fuseGlow.color = c;
        }

        // Bomb body color escalation
        if (bombImage)
        {
            // Base bomb color tinted toward glowColor as health drops
            bombImage.color = Color.Lerp(bombBaseColor, glowColor, escalation);
        }
    }
}
