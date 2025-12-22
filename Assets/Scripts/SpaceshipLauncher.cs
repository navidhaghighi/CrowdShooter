using UnityEngine;

public class SpaceshipLauncher : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animation animationComponent; // Legacy Animation component
    [SerializeField] private string launchClipName = "LaunchClip"; // Name of your launch animation clip

    [Header("Thruster Effects")]
    [SerializeField] private ParticleSystem[] launchParticles; // Array of particle systems

    [Header("Auto Launch")]
    [SerializeField] private bool launchOnStart = true;

    void Start()
    {
        if (launchOnStart)
        {
            Launch();
        }
    }

    public void Launch()
    {
        // Play animation clip
        if (animationComponent != null && animationComponent.GetClip(launchClipName) != null)
        {
            animationComponent.Play(launchClipName);
        }
        else if (animationComponent != null)
            animationComponent.Play();

            // Play all particle systems
            foreach (ParticleSystem ps in launchParticles)
            {
                if (ps != null)
                    ps.Play();
            }
    }
}