using UnityEngine;

public class CoinCounterStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string contextKey = "CoinCounter";

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    private void Awake()
    {
        LevelContext.Instance.RegisterObject(contextKey, this);
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        // Reset per-level coins in CoinBank
        if (CoinBank.Instance != null)
            CoinBank.Instance.ResetLevelCoins();

        IsSuccessful = true;
        IsFinished = true;
    }
}