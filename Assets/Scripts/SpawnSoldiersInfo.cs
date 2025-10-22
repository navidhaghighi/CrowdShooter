using UnityEngine;
using static GunController;

[CreateAssetMenu(menuName = "GateEffects/SpawnSoldiers")]
public class SpawnSoldiersInfo : GateEffectInfo
{
    public GameObject prefab;
    public int count = 1;
    public Vector3 spawnOffset;
    public Vector3 spacing = new Vector3(1.5f, 0f, 1.5f);
    public int columns = 5;
    public float delayAfter = 0.5f;
    public float beginningDelay = 0f;
}