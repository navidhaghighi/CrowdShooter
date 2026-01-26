using UnityEngine;

public class FadeOutWinPanel : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { set; get; }
    public bool IsSuccessful { set; get; }

    public void Reset()
    {
    }

    public void Run()
    {
        WinPanelController winPanel =LevelContext.Instance.GetObject<WinPanelController>("WinPanel");
        if (winPanel != null)
        {
            winPanel.FadeOut();
        }
        else
        {
                       Debug.LogWarning("WinPanelController not found in LevelContext.");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }
        IsFinished = true;
        IsSuccessful = true;
    }

}
