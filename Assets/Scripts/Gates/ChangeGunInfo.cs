using UnityEngine;
using static GunController;

[CreateAssetMenu(menuName = "GateEffects/ChangeGun")]
public class ChangeGunInfo : GateEffectInfo
{
    public GunType newGunType;
    public int requiredHits = 1;
}