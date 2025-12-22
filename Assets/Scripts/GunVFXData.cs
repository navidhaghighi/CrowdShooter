using UnityEngine;

[CreateAssetMenu(menuName = "Gun/GunVFXData")]
public class GunVFXData : ScriptableObject
{
    public GunController.GunType gunType;
    public Color trailColor;
    public Sprite trailSprite;
    public AudioClip fireSound;
}