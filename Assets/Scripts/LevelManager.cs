using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private LevelData[] levels;   // ordered list of levels
    [SerializeField] private LevelLoader levelLoader; // reference to your LevelLoader in scene

    private static int currentIndex = 0;
    private const string LevelIndexKey = "CurrentLevelIndex";

    void Awake()
    {
        if (Instance == null) Instance = this;

        // ✅ Load saved index from PlayerPrefs (default 0 if not set)
        currentIndex = PlayerPrefs.GetInt(LevelIndexKey, 0);
        StartGame();
    }

    public void StartGame()
    {
        LoadLevel(currentIndex);
    }

    public static int GetCurrentLevelIndex()
    {
        return currentIndex;
    }

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
        {
            Debug.LogWarning("LevelManager: Invalid level index.");
            return;
        }

        currentIndex = index;

        // ✅ Save index to PlayerPrefs
        PlayerPrefs.SetInt(LevelIndexKey, currentIndex);
        PlayerPrefs.Save();

        levelLoader.LoadLevel(levels[index]);
    }

    public void LoadNextLevel()
    {
        int nextIndex = currentIndex + 1;
        if (nextIndex < levels.Length)
        {
            LoadLevel(nextIndex);
        }
        else
        {
            Debug.Log("All levels complete! Show end game screen or loop back to menu.");
            //if all levels are complete then load this current level again
            LoadLevel(currentIndex);
            // TODO: trigger end-game UI or restart
        }
    }

    public void RestartLevel()
    {
        LoadLevel(currentIndex);
    }
}
