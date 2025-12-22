using UnityEngine;

public class GunChangeSoldierVFX : MonoBehaviour, IGunChangeReaction
{
    public ParticleSystem gunChangeVFX;
    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        gunChangeVFX.gameObject.SetActive(true);
        gunChangeVFX.Play();

    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }
}
