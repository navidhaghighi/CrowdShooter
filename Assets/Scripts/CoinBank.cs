using UnityEngine;
using UnityEngine.Events;

public class CoinBank : MonoBehaviour,ICoinsEarnedReaction
{
    public static CoinBank Instance { get; private set; }

    public int TotalCoins { get; private set; }



    [SerializeField] private MonoBehaviour[] coinTotalChangedReactionSources;
    private ICoinTotalChangedReaction[] coinTotalChangedReactions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        coinTotalChangedReactions = System.Array.ConvertAll(coinTotalChangedReactionSources, x => x as ICoinTotalChangedReaction);
        TotalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        foreach (var reaction in coinTotalChangedReactions)
        {
            reaction.OnCoinTotalChanged(TotalCoins);
        }
    }

    public void AddCoins(int amount)
    {
        TotalCoins += amount;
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
        foreach (var reaction in coinTotalChangedReactions)
        {
            reaction.OnCoinTotalChanged(TotalCoins);
        }
        PlayerPrefs.SetInt("TotalCoins", TotalCoins);
        PlayerPrefs.Save();
    }

    public void OnCoinsEarned(int amount)
    {
        AddCoins(amount);
    }
}
