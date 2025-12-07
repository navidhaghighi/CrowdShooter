using UnityEngine;

public class SoldierBank : MonoBehaviour
{
    public static SoldierBank Instance { get; private set; }

    private const string SoldierKey = "TotalSoldiers";
    private const string AttackKey = "SoldierAttack";
    private const string DefenseKey = "SoldierDefense";

    public string soldierPrefabPath;
    [SerializeField] private SoldierCostConfig costConfig; // assign in inspector

    public int TotalSoldiers { get; private set; }
    public int SoldierAttack { get; private set; } // attack level
    public int SoldierDefense { get; private set; } // defense level

    private GameObject soldierPrefab;

    [Header("Reaction Sources")]
    [SerializeField] private MonoBehaviour[] soldierBankEventReactionSources;
    [SerializeField] private MonoBehaviour[] attackLevelReactionSources;
    [SerializeField] private MonoBehaviour[] defenseLevelReactionSources;

    private IBankedSoldiersChangedReaction[] soldierBankChangedReactions;
    private IAttackLevelChangedReaction[] attackLevelChangedReactions;
    private IDefenseLevelChangedReaction[] defenseLevelChangedReactions;

    private void Awake()
    {
        soldierBankChangedReactions = System.Array.ConvertAll(
            soldierBankEventReactionSources, x => x as IBankedSoldiersChangedReaction);

        attackLevelChangedReactions = System.Array.ConvertAll(
            attackLevelReactionSources, x => x as IAttackLevelChangedReaction);

        defenseLevelChangedReactions = System.Array.ConvertAll(
            defenseLevelReactionSources, x => x as IDefenseLevelChangedReaction);

        soldierPrefab = Resources.Load<GameObject>(soldierPrefabPath);

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved values
        TotalSoldiers = PlayerPrefs.GetInt(SoldierKey, 1);
        SoldierAttack = PlayerPrefs.GetInt(AttackKey, 1);
        SoldierDefense = PlayerPrefs.GetInt(DefenseKey, 1);

        foreach (var reaction in soldierBankChangedReactions)
            reaction?.OnBankedSoldiersChanged(TotalSoldiers);

        foreach (var reaction in attackLevelChangedReactions)
            reaction?.OnAttackLevelChanged(SoldierAttack);

        foreach (var reaction in defenseLevelChangedReactions)
            reaction?.OnDefenseLevelChanged(SoldierDefense);
    }

    // -------------------------
    // Upgrade Methods (no cost/amount args)
    // -------------------------

    public bool UpgradeSoldierCount()
    {
        int cost = costConfig.GetSoldierCost(TotalSoldiers);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            AddSoldiers(1);
            return true;
        }
        Debug.Log("Not enough coins to upgrade soldier count.");
        return false;
    }

    public void UpgradeAttack()
    {
        int cost = costConfig.GetAttackCost(SoldierAttack);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            SoldierAttack++;
            Save();

            Debug.Log($"Soldier attack level upgraded to {SoldierAttack}");
            foreach (var reaction in attackLevelChangedReactions)
                reaction?.OnAttackLevelChanged(SoldierAttack);

        }
    }

    public void UpgradeDefense()
    {
        int cost = costConfig.GetDefenseCost(SoldierDefense);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            SoldierDefense++;
            Save();

            Debug.Log($"Soldier defense level upgraded to {SoldierDefense}");
            foreach (var reaction in defenseLevelChangedReactions)
                reaction?.OnDefenseLevelChanged(SoldierDefense);

        }
    }

    // -------------------------
    // Core Soldier Management
    // -------------------------

    private void AddSoldiers(int amount)
    {
        TotalSoldiers += amount;
        Save();
        foreach (var reaction in soldierBankChangedReactions)
            reaction?.OnBankedSoldiersChanged(TotalSoldiers);
    }

    public GameObject GetSoldierPrefab()
    {
        return soldierPrefab;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(SoldierKey, TotalSoldiers);
        PlayerPrefs.SetInt(AttackKey, SoldierAttack);
        PlayerPrefs.SetInt(DefenseKey, SoldierDefense);
        PlayerPrefs.Save();
    }
}