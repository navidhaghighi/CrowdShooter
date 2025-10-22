using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Guns/GunData")]
public class GunData : ScriptableObject
{
    public int damageBonus;
    public int rarityMultiplier; // e.g. 1 for common, 2 for rare
    public GunController.GunType type;
    public GameObject gunPrefab;
    public float damage;
    public GameObject bulletPrefab;
    public float fireRate;
    [Tooltip("Icon path in resources")]
    public string iconPath; // Path to the icon asset
    public GameObject impactVFXPrefab;
    public LayerMask hitMask;
    // Add more fields as needed (sound, animation, etc.)
}
