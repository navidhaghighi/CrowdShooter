using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SkullEyeGlow : MonoBehaviour
{
    public Image leftEyeGlow;
    public Image rightEyeGlow;

    [Header("Glow Settings")]
    public Color glowColor = Color.yellow;
    public float flashSpeed = 1.5f;
    public float minAlpha = 0.2f;
    public float maxAlpha = 1f;

    void Start()
    {
        StartCoroutine(FlashEyes());
    }

    IEnumerator FlashEyes()
    {
        while (true)
        {
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * flashSpeed;
                float alpha = Mathf.Lerp(minAlpha, maxAlpha, Mathf.PingPong(t * 2f, 1f));
                SetEyeAlpha(alpha);
                yield return null;
            }
        }
    }

    void SetEyeAlpha(float alpha)
    {
        Color c = glowColor;
        c.a = alpha;
        if (leftEyeGlow) leftEyeGlow.color = c;
        if (rightEyeGlow) rightEyeGlow.color = c;
    }
}
