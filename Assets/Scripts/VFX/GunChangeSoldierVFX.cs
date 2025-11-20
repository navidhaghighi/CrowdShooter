using UnityEngine;

public class GunChangeSoldierVFX : MonoBehaviour, IGunChangeReaction
{
    public ParticleSystem gunChangeVFX;
    public void OnGunChange(GunController.GunType newGunType)
    {
        gunChangeVFX.gameObject.SetActive(true);
        gunChangeVFX.Play();

    }
}
