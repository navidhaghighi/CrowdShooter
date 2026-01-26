using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShowWinPanelStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [Header("Assigned via Inspector")]
    [TextArea]
    public string descriptionText;

    public Sprite backgroundSprite;

    private WinPanelController winPanel;

    public void Run()
    {
        winPanel = LevelContext.Instance.GetObject<WinPanelController>("WinPanel");
        winPanel.gameObject.SetActive(true);
        winPanel.SetWinContent(descriptionText, backgroundSprite,LevelContext.Instance.GetObject<LevelLoader>("LevelLoader").GetCurrentLevelWinReward());
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}