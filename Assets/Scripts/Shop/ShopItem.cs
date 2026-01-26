using UnityEngine;

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/ShopItem")]
public class ShopItem : ScriptableObject
{
    public string itemId;
    public string displayName;
    public Sprite icon;
    public int coinAmount;
    public int price;
    public bool isBundle;
}