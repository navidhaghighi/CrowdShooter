using UnityEngine;

[System.Serializable]
public abstract class GateEffectInfo : ScriptableObject
{
    public Color negativeColor;
    public Color positiveColor;
    public SpawnSectionType section;
    public GateLayoutType layoutType = GateLayoutType.Auto;
    public GameObject gatePrefab;
    public float customX = 0f; // used if layoutType == Custom
    [HideInInspector] public float calculatedLaneWidth;

}

public enum GateLayoutType
{
    Auto,       // default: use section index
    FullWidth,  // spans all sections
    Custom      // uses a custom X position
}
