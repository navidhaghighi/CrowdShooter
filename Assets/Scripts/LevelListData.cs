using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelListData", menuName = "Game/Level List")]
public class LevelListData : ScriptableObject
{
    public List<LevelData> levels;
}


