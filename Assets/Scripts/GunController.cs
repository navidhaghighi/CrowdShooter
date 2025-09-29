using UnityEngine;

public class GunController : MonoBehaviour
{
    public enum GunType { Pistol, Shotgun, Rifle, Laser }
    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;

    public void ApplyUpgrade(int amount)
    {
        upgradeLevel += amount;
        Debug.Log($"Gun upgraded to level {upgradeLevel}");
        // Optionally: modify fire rate, damage, visuals
    }

    public void ChangeGun(GunType newGun)
    {
        currentGun = newGun;
        upgradeLevel = 0;
        Debug.Log($"Gun changed to {newGun}");
        // Optionally: swap bullet prefab, animations, sound
    }
}
