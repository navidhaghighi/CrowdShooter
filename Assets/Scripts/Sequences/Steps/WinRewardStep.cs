using UnityEngine;

public class WinRewardStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        CoinBank.Instance.AddCoins(LevelContext.Instance.GetObject<LevelLoader>("LevelLoader").GetCurrentLevelWinReward());
        IsFinished = true;
        IsSuccessful = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

}
