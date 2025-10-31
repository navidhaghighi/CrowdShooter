using System.Collections;
using UnityEngine;

public class BulletTrail : MonoBehaviour
{
    public float speed = 100f;
    public float lifetime = 0.5f;
    public float fadeDuration = 0.2f;

    private SpriteRenderer spriteRenderer;

    public void Initialize(Vector3 start)
    {
        transform.position = start;
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimateTrail());
    }

    IEnumerator AnimateTrail()
    {
        float elapsed = 0f;
        Vector3 start = transform.position;

        while (elapsed < lifetime)
        {
            float z = start.z + speed * elapsed;
            transform.position = new Vector3(start.x, start.y, z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color original = spriteRenderer.color;

        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            spriteRenderer.color = new Color(original.r, original.g, original.b, 1f - t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}
