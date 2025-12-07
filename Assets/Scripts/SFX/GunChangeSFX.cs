using UnityEngine;

public class GunChangeSFX : MonoBehaviour, IGunChangeReaction
{
    public void OnGunChange(GunController.GunType newGunType)
    {
        // Play a single gunshot sound to mark the change
        //SoundManager.Instance.PlayGunshotOnce(newGunType);
    }
}