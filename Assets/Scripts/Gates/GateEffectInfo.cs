using UnityEngine;

[System.Serializable]
public abstract class GateEffectInfo : ScriptableObject
{
    public Color negativeColor;
    public Color positiveColor;
    public string sectionName;
    public float delayAfter = 0.5f;
    public float beginningdelay = 0.2f;
    public GameObject gatePrefab;
}
