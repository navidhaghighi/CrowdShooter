using UnityEngine;

public class InitializeFailPanelStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string failPanelKey = "FailPanel"; // register FailPanel in LevelContext

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get;  set; }
    public void Run()
    {


        FailPanel failPanel = LevelContext.Instance.GetObject<FailPanel>(failPanelKey);

        if (failPanel != null && CoinBank.Instance != null)
        {
            failPanel.Show(CoinBank.Instance.LevelCoins);
        }
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;

        FailPanel failPanel = LevelContext.Instance.GetObject<FailPanel>(failPanelKey);
        if (failPanel != null)
            failPanel.Hide();
    }
}