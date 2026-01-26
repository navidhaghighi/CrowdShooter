using UnityEngine;

[CreateAssetMenu(fileName = "GunData", menuName = "Guns/GunData")]
public class GunData : ScriptableObject
{
    public int damageBonus;
    public int rarityMultiplier; // e.g. 1 for common, 2 for rare
    public GunController.GunType type;
    public GameObject gunPrefab;
    public int damage;
    public GameObject bulletPrefab;
    public float fireRate;
    [Tooltip("Icon path in resources")]
    public string iconPath; // Path to the icon asset
    public GameObject impactVFXPrefab;
    public LayerMask hitMask;
    [Tooltip("Not to be confused with effect duration , this is the duration of the gun itself not just one of it's effects(stun/burn/slow)")]
    public float duration;
    public float gunRange=15f;

    [Header("Optional Effect")]
    public GunEffectType effectType;
    public float effectDuration = 0f;
    public float effectStrength = 1f; // e.g. slow factor, damage per tick
    public int threshold;

}

public enum GunEffectType
{
    None,
    Stun,
    Slow,
    Burn,
    Poison
}
