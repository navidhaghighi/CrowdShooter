using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "NewObstaclesGateInfo", menuName = "GateEffects/Obstacles Gate Info", order = 1)]
public class ObstaclesGateInfo : GateEffectInfo
{
    public int baseRequiredHits = 5;       // starting hits for first row
    public float rowMultiplier = 1.5f;     // multiplier applied per row
    public int rows = 3;                   // how many rows to spawn
    public int columns = 5;                // how many columns per row
    public float columnSpacing = 2f;       // spacing between columns
    public int requiredHits = 5;            // hits required to clear (dynamic per row)
}

