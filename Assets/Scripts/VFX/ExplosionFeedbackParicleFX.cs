using UnityEngine;

public class ExplosionFeedbackParticleFX : MonoBehaviour,IExplosionFeedbackReaction
{
    [Header("Particle FX Arrays")]
    [SerializeField] private ParticleSystem[] positiveParticles;
    [SerializeField] private ParticleSystem[] negativeParticles;

    public void OnExplosionFeedback(ExplosionFeedbackData data)
    {
        ParticleSystem[] targetArray = data.enemiesKilled > 0 ? positiveParticles : negativeParticles;

        foreach (var ps in targetArray)
        {
            if (ps != null)
            {
                ps.gameObject.SetActive(true);
                ps.Play();
            }
        }
    }
}
