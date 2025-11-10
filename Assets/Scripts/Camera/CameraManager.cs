using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public CameraShake cameraShake;
    public void OnGateActivated(GateActivationPayload payload)
    {
        if (cameraShake != null)
        {
            cameraShake.Shake();
        }
    }

}
