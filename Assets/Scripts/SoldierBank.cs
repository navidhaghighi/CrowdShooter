using UnityEngine;
public class SoldierBank : MonoBehaviour,IGunChangeReaction
{
    private GunController.GunType currentGunType;
    [SerializeField]
    private GunDatabase gunDatabase;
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
    [SerializeField] private MonoBehaviour[] attackUpgradeReactionSources;
    [SerializeField] private MonoBehaviour[] defenseUpgradeReactionSources;

    private IBankedSoldiersChangedReaction[] soldierBankChangedReactions;
    private IAttackUpgradeReaction[] attackUpgradeReactions;
    private IDefenseUpgradeReaction[] defenseUpgradeReactions;

    private void Awake()
    {
        soldierBankChangedReactions = System.Array.ConvertAll(
    soldierBankEventReactionSources, x => x as IBankedSoldiersChangedReaction);

        attackUpgradeReactions = System.Array.ConvertAll(
            attackUpgradeReactionSources, x => x as IAttackUpgradeReaction);

        defenseUpgradeReactions = System.Array.ConvertAll(
            defenseUpgradeReactionSources, x => x as IDefenseUpgradeReaction);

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
    }
    private void Start()
    {
        // Initial sync for soldiers
        foreach (var reaction in soldierBankChangedReactions)
            reaction?.OnSoldiersInitialized(TotalSoldiers);

        // Initial sync for attack
        foreach (var reaction in attackUpgradeReactions)
            reaction?.OnAttackInitialized(SoldierAttack);

        // Initial sync for defense
        foreach (var reaction in defenseUpgradeReactions)
            reaction?.OnDefenseInitialized(SoldierDefense);
    }

    // -------------------------
    // Upgrade Methods
    // -------------------------

    public SoldierCostConfig GetCostConfig()
    {
        return costConfig;
    }

    public void UpgradeSoldierCount()
    {
        int cost = costConfig.GetSoldierCost(TotalSoldiers);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            AddSoldiers(1);
        }
    }

    public void UpgradeAttack()
    {
        int cost = costConfig.GetAttackCost(SoldierAttack);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            int oldValue = DamageCalculator.CalculateDamage(gunDatabase, currentGunType, 1f);

            SoldierAttack++; // increment

            int newValue = DamageCalculator.CalculateDamage(gunDatabase, currentGunType, 1f);

            Save();

            // ✅ Pass the new SoldierAttack level (after increment)
            NotifyAttackUpgrade(oldValue, newValue, SoldierAttack);
        }
    }
    public void UpgradeDefense()
    {
        int cost = costConfig.GetDefenseCost(SoldierDefense);
        if (CoinBank.Instance != null && CoinBank.Instance.SpendCoins(cost))
        {
            int oldValue = GetDefenseValue(SoldierDefense);
            SoldierDefense++;
            int newValue = GetDefenseValue(SoldierDefense);

            Save();

            NotifyDefenseUpgrade(oldValue, newValue, SoldierDefense);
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

    // -------------------------
    // Value Calculation Helpers
    // -------------------------

    private int GetAttackValue(int level)
    {
        // Compute “attack value” as actual damage with current gun at the given level.

        return DamageCalculator.CalculateDamageForAttackLevel(gunDatabase, currentGunType, level);
    }

    private int GetDefenseValue(int level)
    {
        // Show a readable defense metric (percent reduction recommended)
        return DefenseCalculator.GetDefensePercent(level);
        // Or, if your UI expects a raw armor number:
        // return DefenseCalculator.GetArmorValue(level);
    }

    // -------------------------
    // Notify Helpers
    // -------------------------

    private void NotifyAttackUpgrade(int oldValue, int newValue, int level)
    {
        foreach (var reaction in attackUpgradeReactions)
            reaction?.OnAttackUpgrade(oldValue, newValue, level);
    }

    private void NotifyDefenseUpgrade(int oldValue, int newValue, int level)
    {
        foreach (var reaction in defenseUpgradeReactions)
            reaction?.OnDefenseUpgrade(oldValue, newValue, level);
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
        currentGunType = gunType;
        // After loading saved values, notify with current and next values
        int currentAttackValue = GetAttackValue(SoldierAttack);
        int nextAttackValue = GetAttackValue(SoldierAttack + 1);

        int currentDefenseValue = GetDefenseValue(SoldierDefense);
        int nextDefenseValue = GetDefenseValue(SoldierDefense + 1);

        //NotifyAttackUpgrade(currentAttackValue, nextAttackValue, SoldierAttack);
        //NotifyDefenseUpgrade(currentDefenseValue, nextDefenseValue, SoldierDefense);
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
    }
}