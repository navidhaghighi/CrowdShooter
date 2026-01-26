using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ParticleSystem))]
public class AutoDeactivateParticle : MonoBehaviour
{
    private ParticleSystem ps;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        // Start coroutine to disable after particle finishes
        StartCoroutine(DeactivateAfterPlay());
    }

    private IEnumerator DeactivateAfterPlay()
    {
        // Wait for particle duration + max lifetime
        float delay = ps.main.duration + ps.main.startLifetime.constantMax;
        yield return new WaitForSeconds(delay);

        // Deactivate the GameObject
        gameObject.SetActive(false);
    }
}