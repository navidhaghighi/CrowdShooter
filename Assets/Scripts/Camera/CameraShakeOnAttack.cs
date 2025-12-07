using UnityEngine;

public class CameraShakeOnAttack : MonoBehaviour, IAttackHappenedReaction
{
    [Header("Context Key")]
    [SerializeField] private string cameraKey = "CameraShake"; // identifier/tag in LevelContext

    private CameraShake cameraShake;

    void Awake()
    {
        // ✅ Resolve CameraShake component from LevelContext
        var cam = LevelContext.Instance.GetObject<CameraShake>(cameraKey);
        if (cam != null)
        {
            cameraShake = cam.GetComponent<CameraShake>();
        }

        if (cameraShake == null)
            Debug.LogWarning($"CameraShakeOnAttack: No CameraShake found on camera with key '{cameraKey}' in LevelContext.");
    }


    public void OnAttackHappened()
    {
        if (cameraShake != null)
        {
            cameraShake.Shake(); // ✅ delegate to existing CameraShake script
        }
    }
}
