using UnityEngine;

public class GunShotSFX : MonoBehaviour, IGunShotTarget
{
    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        // Decide which gun type is currently active
        GunController.GunType currentGun = GunController.Instance.currentGunType;
        // ^ Replace with however you track the active gun in your system

        // Play a single-shot sound at the firing position
        SoundManager.Instance.PlayGunshotOnce(currentGun);

        // Optional: spawn a muzzle flash or tracer effect here
        // Example:
        // VFXManager.Instance.SpawnMuzzleFlash(startPosition, direction);
    }
}