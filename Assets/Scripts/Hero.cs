using UnityEngine;
using UnityEngine.UI;

public class Hero : CombatUnit
{
    public string heroName;
    public Sprite heroIcon;
    public int rarity;

    public int armor;

    public Slider shieldSlider;

    // You can add hero-specific logic here later (e.g. passive skills, unlock FX)

    public void SetSheild(int armorValue)
    {
        // Implement armor logic here
        // For example, increase max health or reduce incoming damage
        shieldSlider.gameObject.SetActive(true);
        shieldSlider.value = armorValue;
    }
}
