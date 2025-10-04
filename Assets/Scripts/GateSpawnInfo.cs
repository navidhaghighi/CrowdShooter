using UnityEngine;

[CreateAssetMenu(fileName = "NewGateSpawnData", menuName = "Game/Gate Spawn Data")]

[System.Serializable]
public class GateSpawnInfo : SpawnInfo
{
    public GateEffectType effectType;
    public int effectValue;
    public GunController.GunType newGunType;
    public int requiredHits;
    public GatePlacement gatePlacement = GatePlacement.Center;
}