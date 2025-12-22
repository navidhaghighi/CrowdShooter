using UnityEngine;
using TMPro;
using System.Collections;

public class DamageText : MonoBehaviour
{
    public TextMeshProUGUI textMesh;
    public float floatSpeed = 1f;
    public float fadeDuration = 0.8f;
    public float punchScale = 1.5f;

    private Vector3 startScale;

    void Awake()
    {
        startScale = transform.localScale;
    }

    public void Initialize(int damage, Color color)
    {
        textMesh.text = damage.ToString();
        textMesh.color = color;
        StartCoroutine(Animate());
    }

    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward;
    }


    IEnumerator Animate()
    {
        Vector3 punch = startScale * punchScale;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            // Float upward
            transform.position += Vector3.up * floatSpeed * Time.deltaTime;

            // Scale punch
            float t = elapsed / fadeDuration;
            transform.localScale = Vector3.Lerp(punch, startScale, Mathf.SmoothStep(0f, 1f, t));

            // Fade out
            Color c = textMesh.color;
            c.a = Mathf.Lerp(1f, 0f, t);
            textMesh.color = c;

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
