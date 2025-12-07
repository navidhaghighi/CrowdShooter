using UnityEngine;

public class RewardManager : MonoBehaviour, ILevelEvents
{
    public const string soldierHerdId = "SoldierHerdController";
    public int coinsEarned { get; private set; }

    [SerializeField] private MonoBehaviour[] coinsEarnedEventSources;
    private ICoinsEarnedReaction[] coinsEarnedReactions;

    private void Awake()
    {
        coinsEarnedReactions = System.Array.ConvertAll(coinsEarnedEventSources, x => x as ICoinsEarnedReaction);
    }

    public void OnLevelWon(LevelData level)
    {
        // Example calculation
        int soldiersRemaining = LevelContext.Instance.GetObject<SoldierHerdController>(soldierHerdId).SoldierCount;
        int gatesShot = gateManager.GetDestroyedGateCount();

        coinsEarned = level.baseCoinReward
                    + soldiersRemaining * level.coinRewardPerSoldier
                    + gatesShot * level.coinRewardPerGate;
        foreach (var eventItem in coinsEarnedReactions)
        {
            eventItem.OnCoinsEarned(coinsEarned);
        }

    }

    public void OnLevelFailed(LevelData level)
    {
        coinsEarned = 0;
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnStartSequenceEnded()
    {
        throw new System.NotImplementedException();
    }

    public void OnStartSequenceBegan()
    {
        throw new System.NotImplementedException();
    }

    // Inject references to managers
    [SerializeField] private GateManager gateManager;
}
