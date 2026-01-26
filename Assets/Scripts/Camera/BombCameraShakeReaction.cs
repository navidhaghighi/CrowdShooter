using UnityEngine;

public class BombCameraShakeReaction : MonoBehaviour, IBombReaction,ISelfExplodeReaction
{
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.3f;

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        // Optional: preload or prep shake visuals
    }

    public void OnCountdownUpdate(float progress)
    {
        // Optional: sync with glow or pulse
    }

    public void OnExplode(GameObject bomb)
    {

        //CameraShake.Instance.duration = shakeDuration;
        CameraShake.Instance.magnitude = shakeMagnitude;
        CameraShake.Instance.Shake();
    }

    public void OnSelfExplodeStart(GameObject bomber, Transform target)
    {
    }

    public void OnTimedOut(GameObject bomber)
    {
    }
}
