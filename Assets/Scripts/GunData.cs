using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Guns/GunData")]
public class GunData : ScriptableObject
{
    public GunController.GunType type;
    public GameObject gunPrefab;
    public float damage;
    public GameObject bulletPrefab;
    public float fireRate;
    [Tooltip("Icon path in resources")]
    public string iconPath; // Path to the icon asset
    // Add more fields as needed (sound, animation, etc.)
}
