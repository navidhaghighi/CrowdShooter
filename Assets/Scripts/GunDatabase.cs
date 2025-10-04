using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GunDatabase", menuName = "Guns/GunDatabase")]
public class GunDatabase : ScriptableObject
{
    public List<GunData> guns;

    public GunData GetGun(GunController.GunType type)
    {
        return guns.Find(g => g.type == type);
    }
}
