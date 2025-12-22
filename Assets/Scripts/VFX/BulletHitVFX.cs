using UnityEngine;
using static GunController;

public class BulletHitVFX : MonoBehaviour, IGunShotReaction
{
    [SerializeField] private Vector3 offset = Vector3.zero;

    public void OnGunShot(GunType gunType, Vector3 startPosition, Vector3 direction, float distance)
    {
        // Ensure direction is normalized
        Vector3 dir = direction.normalized;

        // If direction is negative on Z, flip the offset
        Vector3 appliedOffset = offset;
        if (dir.z < 0f)
        {
            appliedOffset = -offset;
        }

        // Move along direction by distance, then apply offset
        Vector3 pos = startPosition + dir * distance + appliedOffset;

        FXPoolManager.Instance.SpawnHitFX(gunType, pos);
    }
}