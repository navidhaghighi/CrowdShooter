using UnityEngine;
using static GunController;

[CreateAssetMenu(menuName = "GateEffects/SpikeGate")]
public class SpikeGateInfo : GateEffectInfo
{
    public int soldiersCount = -10;//the number will begin with negative and will increase to positive when player shoots it
}