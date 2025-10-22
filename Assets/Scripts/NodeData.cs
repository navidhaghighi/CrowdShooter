using UnityEngine;

[CreateAssetMenu(menuName = "Map/NodeData")]
public class NodeData : ScriptableObject
{
    public string nodeName;
    public int enemyPower;
    public Sprite icon;
    public bool isUnlocked;
}
