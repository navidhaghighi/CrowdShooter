using UnityEngine;
using UnityEngine.Events;

public class CoinBank : MonoBehaviour, ICoinsEarnedReaction, IHerdClearedReaction
{
    private int incomeLevel = 1;
    public int IncomeLevel => incomeLevel;
    public static CoinBank Instance { get; private set; }

    public int TotalCoins { get; private set; }
    public int LevelCoins { get; private set; }   // coins gathered in current level

    [SerializeField] private MonoBehaviour[] coinTotalChangedReactionSources;
    private ICoinTotalChangedReaction[] coinTotalChangedReactions;

    [SerializeField] private MonoBehaviour[] incomeLevelChangedReactionSources;
    private IIncomeUpgradeReaction[] incomeLevelChangedReactions;

    [Header("Coin Reward Setup")]
    [SerializeField] private CoinRewardSpawner coinRewardSpawner; // assign in inspector
    [SerializeField]
    private SoldierCostConfig costConfig;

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

        incomeLevelChangedReactions = System.Array.ConvertAll(
            incomeLevelChangedReactionSources, x => x as IIncomeUpgradeReaction);
        incomeLevel = PlayerPrefs.GetInt("IncomeLevel", 1);
        foreach (var item in incomeLevelChangedReactions)
        {
            item.OnIncomeInitialized(incomeLevel);
        }

        TotalCoins = PlayerPrefs.GetInt("TotalCoins", 0);

        foreach (var reaction in coinTotalChangedReactions)
        {
            reaction?.OnCoinTotalChanged(TotalCoins);
        }
    }

    public void AddCoins(int baseAmount)
    {
        float multiplier = GetIncomeMultiplier();
        int finalAmount = Mathf.RoundToInt(baseAmount * multiplier);

        TotalCoins += finalAmount;
        LevelCoins += finalAmount;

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


    public void UpgradeIncome()
    {
        int cost = costConfig.GetIncomeCost(incomeLevel);
        if (SpendCoins(cost))
        {
            incomeLevel++;
            PlayerPrefs.SetInt("IncomeLevel", incomeLevel);
            PlayerPrefs.Save();

            foreach (var reaction in incomeLevelChangedReactions)
            {
                reaction?.OnIncomeUpgrade(incomeLevel);
            }
            Debug.Log($"Income upgraded to level {incomeLevel}");
        }
    }


    public void OnCoinsEarned(int amount) => AddCoins(amount);

    public void OnGateCleared(Gate gate, int rewardAmount, Vector3 position)
    {
        AddCoins(rewardAmount); // internally applies multiplier

        int finalAmount = Mathf.RoundToInt(rewardAmount * GetIncomeMultiplier());
        if (coinRewardSpawner != null)
            coinRewardSpawner.SpawnCoinsAt(position, finalAmount);
    }

    public void OnHerdCleared(EnemyHerdController herd)
    {
        if (herd == null) return;

        InlineEnemySpawn spawnInfo = herd.SpawnInfo;
        int baseReward = spawnInfo.count;

        // Apply income multiplier
        float multiplier = GetIncomeMultiplier();
        int rewardAmount = Mathf.RoundToInt(baseReward * multiplier);

        AddCoins(baseReward); // AddCoins already applies multiplier internally

        if (coinRewardSpawner != null)
            coinRewardSpawner.SpawnCoinsAt(herd.transform.position, rewardAmount);
    }

    public float GetIncomeMultiplier()
    {
        return 1f + (incomeLevel - 1) * 0.1f; // Each level adds +10%
    }

    /// <summary>
    /// Reset coins gathered this level.
    /// </summary>
    public void ResetLevelCoins()
    {
        LevelCoins = 0;
    }
}