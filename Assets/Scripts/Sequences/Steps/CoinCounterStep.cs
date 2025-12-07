using UnityEngine;

public class CoinCounterStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string contextKey = "CoinCounter"; // register in LevelContext
    private int coinCount;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private void Awake()
    {
        // Register this counter in LevelContext so other systems can query it
        LevelContext.Instance.RegisterObject(contextKey, this);
    }

    public void Reset()
    {
        coinCount = 0;
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        // Start counting coins for this level
        Reset();
        IsSuccessful = true;
        IsFinished = true;
    }

    /// <summary>
    /// Call this whenever the player acquires coins in the level.
    /// </summary>
    public void AddCoins(int amount)
    {
        CoinBank.Instance.AddCoins(amount);

        coinCount += amount;
        Debug.Log($"CoinCounterStep: Player now has {coinCount} coins in this level.");
    }

    /// <summary>
    /// Call this when the level ends (fail or success).
    /// Flushes current coins into CoinBank and resets.
    /// </summary>
    public void EndLevel()
    {
        Debug.Log($"CoinCounterStep: Level ended with {coinCount} coins.");

        if (coinCount > 0 && CoinBank.Instance != null)
        {
            Debug.Log($"CoinCounterStep: Added {coinCount} to CoinBank. Total = {CoinBank.Instance.TotalCoins}");
        }

        Reset();
    }

    public int CurrentCoins => coinCount;
}