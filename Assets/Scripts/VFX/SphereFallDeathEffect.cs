using System.Collections;
using UnityEngine;

public class SphereFallEffect : MonoBehaviour, IDeathReaction, IGateValueReaction
{
    [Header("Death Effect")]
    [SerializeField]
    private ParticleSystem deathParticles;   // Assign your particle effect prefab here
    [SerializeField]
    private Transform deathTransform;        // Position where the effect should play
    [SerializeField]
    private float particleDelay;

    public void OnDeath()
    {
        if (deathParticles == null || deathTransform == null)
        {
            Debug.LogWarning("DeathParticles or DeathTransform not assigned!");
            return;
        }

        CoroutineManager.Instance. RunCoroutine(PlayParticles());
    }

    private IEnumerator PlayParticles()
    {
        if (particleDelay > 0)
            yield return new WaitForSeconds(particleDelay);

        // Detach particle system from parent so it survives enemy deactivation
        deathParticles.transform.SetParent(null);
        deathParticles.gameObject.SetActive(true);

        // Move particle system to death position
        deathParticles.transform.position = deathTransform.position;

        // Play the particle effect
        deathParticles.Play();

    }

    public void OnGateValueChanged(int value)
    {
        if (value == 0)
        {
            CoroutineManager.Instance.RunCoroutine(PlayParticles());
        }
    }
}