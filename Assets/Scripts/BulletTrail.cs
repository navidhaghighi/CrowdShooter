using System.Collections;
using UnityEngine;

public class BulletTrail : MonoBehaviour
{
    public float speed = 100f;
    public float fadeDuration = 0.2f;

    private Vector3 target;
    private SpriteRenderer spriteRenderer;

    public void Initialize(Vector3 start, Vector3 end)
    {
        transform.position = start;
        target = end;
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimateTrail());
    }

    IEnumerator AnimateTrail()
    {
        float distance = Vector3.Distance(transform.position, target);
        float duration = distance / speed;
        float elapsed = 0f;

        Vector3 start = transform.position;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(start, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = target;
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
