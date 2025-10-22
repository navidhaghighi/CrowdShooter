using UnityEngine;

[CreateAssetMenu(menuName = "Player/HeroData")]
public class HeroData : ScriptableObject
{
    public string heroName;
    public int level;
    public int basePower;
    public float attackPower;
    public float health;
    public float passiveBonus;
    public float synergyMultiplier;
    public float shield;
    //texture path in resources
    public string iconTexture;
    // Prefab path in resources
    public string heroPrebabPath;
    public string heroDataPath;
    public int cost;
    public GunController.GunType gunType;

    public float GetStrength()
    {
        return attackPower * 1.2f + health * 0.5f + passiveBonus + synergyMultiplier;
    }
}
