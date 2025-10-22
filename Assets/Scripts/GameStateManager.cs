using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    public string selectedZoneName;
    public int selectedEnemyPower;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void SelectZone(LevelData selectedLevel)
    {
        selectedZoneName = selectedLevel.levelName;
        LevelTracker.CurrentLevel = selectedLevel;

        // Optionally reload zone markers
        foreach (LevelMapDisplay zone in FindObjectsOfType<LevelMapDisplay>())
        {
            zone.gameObject.SetActive(true); // Re-evaluate Start()
        }
    }


    public void SetSelectedZone(string zoneName, int enemyPower)
    {
        selectedZoneName = zoneName;
        selectedEnemyPower = enemyPower;
    }
}
