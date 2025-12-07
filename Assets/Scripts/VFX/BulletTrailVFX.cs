using UnityEngine;

public class BulletTrailVFX : MonoBehaviour, IGunShotReaction, IGunChangeReaction
{
    private GunController.GunType currentGunType;

    public void OnGunChange(GunController.GunType newGunType)
    {
        currentGunType = newGunType;
    }

    public void OnGunShot(Vector3 startPosition, Vector3 direction, float distance)
    {
        Color trailColor = GetTrailColor(currentGunType);
        FXPoolManager.Instance.SpawnBulletTrail(startPosition, direction, distance, trailColor);
    }


    private Color GetTrailColor(GunController.GunType gunType)
    {
        switch (gunType)
        {
            case GunController.GunType.Pistol: return Color.white;
            case GunController.GunType.AK47: return Color.yellow;
            case GunController.GunType.Laser: return Color.red;
            case GunController.GunType.Shotgun: return new Color(1f, 0.5f, 0f); // orange
            default: return Color.gray;
        }
    }
}
