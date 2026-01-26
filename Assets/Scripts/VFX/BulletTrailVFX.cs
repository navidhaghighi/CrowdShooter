using UnityEngine;
using System.Collections.Generic;

public class BulletTrailVFX : MonoBehaviour, IGunShotTarget, IGunChangeReaction
{
    [SerializeField] private List<GunVFXData> vfxDataList;
    private Dictionary<GunController.GunType, GunVFXData> vfxLookup;

    private void Awake()
    {
        vfxLookup = new Dictionary<GunController.GunType, GunVFXData>();
        foreach (var data in vfxDataList)
        {
            if (!vfxLookup.ContainsKey(data.gunType))
                vfxLookup.Add(data.gunType, data);
        }
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
    }

    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        if (vfxLookup.TryGetValue(GunController.Instance.currentGunType, out var vfx))
        {
            // ✅ Pass both color and sprite
            FXPoolManager.Instance.SpawnBulletTrail(GunController.Instance.currentGunType, startPosition, direction, distance, vfx.trailColor, vfx.trailSprite);

            if (vfx.fireSound != null)
                AudioSource.PlayClipAtPoint(vfx.fireSound, startPosition);
        }
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }

}