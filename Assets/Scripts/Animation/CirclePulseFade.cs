using UnityEngine;
using UnityEngine.UI;

public class CirclePulseFadeUI : MonoBehaviour
{
    public float pulseDuration = 1.5f;
    public float maxScale = 1.5f;
    public float minAlpha = 0f;
    public Color baseColor = Color.blue;

    public float initialDelay = 0f; // ⬅️ Add this to stagger multiple circles

    private Image img;
    private float timer;
    private bool started = false;

    void Start()
    {
        img = GetComponent<Image>();
        transform.localScale = Vector3.one;
        img.color = baseColor;
        timer = -initialDelay; // ⬅️ Start timer negative so it waits before pulsing
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Wait until initial delay has passed
        if (timer < 0f) return;

        float t = (timer % pulseDuration) / pulseDuration;

        // Scale pulse
        float scale = Mathf.Lerp(1f, maxScale, t);
        transform.localScale = new Vector3(scale, scale, 1f);

        // Fade alpha
        float alpha = Mathf.Lerp(1f, minAlpha, t);
        img.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
    }
}