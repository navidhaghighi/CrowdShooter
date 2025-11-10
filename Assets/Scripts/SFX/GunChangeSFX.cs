using System;
using UnityEngine;

public class GunChangeSFX : MonoBehaviour,IGunChangeReaction
{
    public void OnGunChange(GunController.GunType newGunType)
    {

        SoundManager.Instance.StartPersistentGunfire(newGunType, 1);
    }

}
