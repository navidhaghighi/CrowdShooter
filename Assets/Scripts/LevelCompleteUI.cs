using UnityEngine;

public class LevelCompleteUI : MonoBehaviour
{
    public GameObject levelCompletePanel;
    public static LevelCompleteUI Instance; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
    }

    public void ShowLevelComplete()
    {
        levelCompletePanel.SetActive(true);
    }

}
