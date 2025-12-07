using UnityEngine;
using UnityEngine.VFX;

public class SpawnVFXStep : MonoBehaviour, IGameplayStep
{
    public string vfxEffectName;
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

    public void Reset()
    {
    }

    public void Run()
    {
        // Spawn VFX logic here
        // For example, instantiate a particle system or play an animation
        // Mark the step as finished and successful
        FXManager.Instance.SpawnFX(vfxEffectName, transform.position);
        IsSuccessful = true;
        IsFinished = true;
    }
}
