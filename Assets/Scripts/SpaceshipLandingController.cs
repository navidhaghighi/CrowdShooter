using UnityEngine;

public class SpaceshipLandingController : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animation animationComponent; // Legacy Animation component
    [SerializeField] private string landingClipName = "Landing"; // Name of your landing clip

    [Header("Particles")]
    [SerializeField] private ParticleSystem[] landingParticles; // Array of particle systems

    private bool isLanding = false;
    private bool hasLanded = false;

    public bool HasLanded => hasLanded;

    void Update()
    {
        // ✅ Trigger landing animation once
        if (isLanding && !hasLanded)
        {
            TriggerLandingAnimation();
            isLanding = false; // stop checking once animation is triggered
        }

        // ✅ Check if the animation finished
        if (animationComponent != null
            && !animationComponent.isPlaying
            && !hasLanded
            && !isLanding)
        {
            hasLanded = true;
            Debug.Log("Spaceship has landed (via Animation component)!");

            // ⛔ Stop all particles once animation is finished
            foreach (ParticleSystem ps in landingParticles)
            {
                if (ps != null)
                    ps.Stop();
            }
        }
    }

    public void BeginLanding()
    {
        isLanding = true;
        hasLanded = false;
    }

    private void TriggerLandingAnimation()
    {
        if (animationComponent != null)
        {
            if (animationComponent.GetClip(landingClipName) != null)
            {
                animationComponent.Play(landingClipName);

                // 🎇 Play all assigned particle systems
                foreach (ParticleSystem ps in landingParticles)
                {
                    if (ps != null)
                        ps.Play();
                }
            }
            else
            {
                Debug.LogWarning($"SpaceshipLandingController: Clip '{landingClipName}' not found!");
            }
        }
        else
        {
            Debug.LogWarning("SpaceshipLandingController: Animation component not assigned!");
        }
    }
}