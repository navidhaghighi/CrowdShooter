using UnityEngine;
using static GunController;

[CreateAssetMenu(menuName = "GateEffects/MultiplySoldiers")]
public class MultiplySoldiersInfo : GateEffectInfo
{
    public int soldiersCount = -10;//the number will begin with negative and will increase to positive when player shoots it
}