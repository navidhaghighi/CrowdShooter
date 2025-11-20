using UnityEngine;
using System.Collections;

public class DomeExplosionFX : MonoBehaviour
{
    [SerializeField] private float domeDuration = 0.4f; // expand time
    [SerializeField] private float fadeDelay = 0.5f;    // fade before destroy

    private float radius;

    public void Play(float explosionRadius)
    {
        radius = explosionRadius;
        StartCoroutine(AnimateDome());
    }

    private IEnumerator AnimateDome()
    {
        float elapsed = 0f;
        Vector3 startScale = Vector3.one * 0.1f; // tiny but visible
        Vector3 endScale = Vector3.one * radius * 2f; // ✅ uniform scaling

        while (elapsed < domeDuration)
        {
            float t = elapsed / domeDuration;
            transform.localScale = Vector3.Lerp(startScale, endScale, Mathf.SmoothStep(0f, 1f, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(fadeDelay);
        Destroy(gameObject);
    }

}
