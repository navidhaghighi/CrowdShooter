using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    [Header("Impulse Source (assign in Inspector)")]
    [SerializeField] private CinemachineImpulseSource impulseSource;

    [Header("Legacy alias for existing code")]
    // Some of your other scripts reference `magnitude`. Map it to amplitude here.
    [SerializeField] private float amplitude = 1f;
    public float magnitude { get => amplitude; set => amplitude = value; }

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Fire a one-shot impulse using the Impulse Source's Inspector settings.
    /// </summary>
    public void Shake()
    {
        if (impulseSource == null)
        {
            Debug.LogWarning("CameraShake: ImpulseSource not assigned.");
            return;
        }

        // If you want to scale the impulse by code, use GenerateImpulse with a velocity vector.
        // Otherwise, just call GenerateImpulse() to use the Inspector-defined envelope.
        impulseSource.GenerateImpulse();
    }

    /// <summary>
    /// Optional: scale the impulse by a factor (e.g., small hit vs big explosion).
    /// </summary>
    public void ShakeScaled(float scale)
    {
        if (impulseSource == null)
        {
            Debug.LogWarning("CameraShake: ImpulseSource not assigned.");
            return;
        }

        // Generate an impulse with a velocity vector whose magnitude scales the effect.
        // Direction is arbitrary for screen shake; magnitude is what matters.
        impulseSource.GenerateImpulse(Vector3.up * Mathf.Max(0f, scale));
    }
}