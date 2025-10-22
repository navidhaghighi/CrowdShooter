using UnityEngine;
using UnityEngine.UI;

public class LevelMapDisplay : MonoBehaviour
{
    public LevelData levelData;
    public GameObject levelUIRoot; // Parent object to enable/disable

    void Start()
    {
        bool isActiveZone = LevelTracker.CurrentLevel == levelData;
        levelUIRoot.SetActive(isActiveZone);
    }
}
