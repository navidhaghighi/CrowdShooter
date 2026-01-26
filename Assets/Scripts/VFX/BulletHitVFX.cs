using UnityEngine;
using static GunController;

public class BulletHitVFX : MonoBehaviour, IGunShotTarget
{
    [SerializeField] private Vector3 offset = Vector3.zero;

    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        Vector3 dir = direction.normalized;

        // Flip offset if shooting backward
        Vector3 appliedOffset = offset;
        if (dir.z < 0f)
            appliedOffset = -offset;

        // Compute impact position
        Vector3 pos = startPosition + dir * distance + appliedOffset;

        // Force Y to match gun height
        pos.y = startPosition.y;


        FXPoolManager.Instance.SpawnHitFX(GunController.Instance.currentGunType, pos);
    }
}