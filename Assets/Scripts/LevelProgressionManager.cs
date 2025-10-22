using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LevelProgressionManager : MonoBehaviour
{
    public static LevelProgressionManager Instance { get; private set; }

    private HashSet<LevelData> completedLevels = new HashSet<LevelData>();
    private List<MapNode> mapNodes = new List<MapNode>();

    public LevelData CurrentLevel { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadProgress(); // Load progress immediately
    }

    /// <summary>
    /// Called from map scene or LevelSelector to register active MapNodes
    /// </summary>
    public void RegisterMapNodes(List<MapNode> nodes)
    {
        mapNodes = nodes;
        DetermineCurrentLevel();
        UpdateMapNodeStates();
    }

    public void MarkLevelComplete(LevelData level)
    {
        if (!completedLevels.Contains(level))
        {
            completedLevels.Add(level);
            SaveProgress();
            DetermineCurrentLevel();
            UpdateMapNodeStates();
        }
    }

    private void DetermineCurrentLevel()
    {
        if (mapNodes == null || mapNodes.Count == 0)
        {
            CurrentLevel = null;
            return;
        }

        foreach (var node in mapNodes)
        {
            if (!completedLevels.Contains(node.levelData))
            {
                CurrentLevel = node.levelData;
                return;
            }
        }

        CurrentLevel = null; // All levels completed
    }

    private void UpdateMapNodeStates()
    {
        if (mapNodes == null || CurrentLevel == null) return;

        foreach (var node in mapNodes)
        {
            if (node == null || node.levelData == null) continue;

            if (node.levelData == CurrentLevel)
            {
                node.SetAsCurrentLevel(); // Highlight current mission
            }
            else if (IsLevelCompleted(node.levelData))
            {
                node.SetAsPassedLevel(); // Show passed visual
            }
            else
            {
                node.SetAsLockedLevel(); // Dim or lock visuals
                node.DisableCollider();  // Prevent interaction
            }
        }
    }

    public bool IsLevelCompleted(LevelData level) => completedLevels.Contains(level);

    public List<LevelData> GetUnlockedLevels()
    {
        List<LevelData> unlocked = new List<LevelData>();

        foreach (var node in mapNodes)
        {
            unlocked.Add(node.levelData);
            if (!completedLevels.Contains(node.levelData)) break;
        }

        return unlocked;
    }

    private void SaveProgress()
    {
        string keys = string.Join(",", completedLevels.Select(l => l.levelName));
        PlayerPrefs.SetString("CompletedLevelIDs", keys);
        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        string keys = PlayerPrefs.GetString("CompletedLevelIDs", "");
        string[] ids = keys.Split(',');
        completedLevels.Clear();

        foreach (string id in ids)
        {
            var level = Resources.LoadAll<LevelData>("")
                                 .FirstOrDefault(l => l.levelName == id);
            if (level != null)
                completedLevels.Add(level);
        }
    }
}
