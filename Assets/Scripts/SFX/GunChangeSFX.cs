using UnityEngine;

public class GunChangeSFX : MonoBehaviour, IGunChangeReaction
{
    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        // Play a single gunshot sound to mark the change
        //SoundManager.Instance.PlayGunshotOnce(newGunType);
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }
}