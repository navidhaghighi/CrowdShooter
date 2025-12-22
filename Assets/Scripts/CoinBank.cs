using UnityEngine;
using UnityEngine.Events;

public class CoinBank : MonoBehaviour, ICoinsEarnedReaction, IHerdClearedReaction
{
    public static CoinBank Instance { get; private set; }

    public int TotalCoins { get; private set; }
    public int LevelCoins { get; private set; }   // coins gathered in current level

    [SerializeField] private MonoBehaviour[] coinTotalChangedReactionSources;
    private ICoinTotalChangedReaction[] coinTotalChangedReactions;

    [Header("Coin Reward Setup")]
    [SerializeField] private CoinRewardSpawner coinRewardSpawner; // assign in inspector

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        coinTotalChangedReactions = System.Array.ConvertAll(
            coinTotalChangedReactionSources, x => x as ICoinTotalChangedReaction);


        TotalCoins = PlayerPrefs.GetInt("TotalCoins", 0);

        foreach (var reaction in coinTotalChangedReactions)
        {
            reaction?.OnCoinTotalChanged(TotalCoins);
        }
    }

    public void AddCoins(int amount)
    {
        TotalCoins += amount;
        LevelCoins += amount;   // track per-level coins
        Save();
    }

    public bool SpendCoins(int amount)
    {
        if (TotalCoins < amount) return false;
        TotalCoins -= amount;
        Save();
        return true;
    }

    private void Save()
    {

        PlayerPrefs.SetInt("TotalCoins", TotalCoins);
        PlayerPrefs.Save();


        foreach (var reaction in coinTotalChangedReactions)
        {
            reaction?.OnCoinTotalChanged(TotalCoins);
        }
    }

    public void OnCoinsEarned(int amount) => AddCoins(amount);

    public void OnGateCleared(Gate gate, int rewardAmount, Vector3 position)
    {
        AddCoins(rewardAmount);

        if (coinRewardSpawner != null)
            coinRewardSpawner.SpawnCoinsAt(position, rewardAmount);
    }

    public void OnHerdCleared(EnemyHerdController herd)
    {
        if (herd == null) return;
        InlineEnemySpawn spawnInfo = herd.SpawnInfo;
        int rewardAmount = spawnInfo.count;

        AddCoins(rewardAmount);

        if (coinRewardSpawner != null)
            coinRewardSpawner.SpawnCoinsAt(herd.transform.position, rewardAmount);
    }

    /// <summary>
    /// Reset coins gathered this level.
    /// </summary>
    public void ResetLevelCoins()
    {
        LevelCoins = 0;
    }
}