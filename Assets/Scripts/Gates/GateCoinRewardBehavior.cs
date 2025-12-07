using UnityEngine;

public class GateCoinRewardBehavior : GateBehaviorBase
{
    private int rewardPerHit;
    private CoinCounterStep coinCounter;

    protected override void AfterInitialize()
    {
        coinCounter = LevelContext.Instance.GetObject<CoinCounterStep>("CoinCounter");
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (coinCounter != null)
        {
            int reward = rewardPerHit * amount;
            coinCounter.AddCoins(reward);

            Debug.Log($"GateRewardBehavior: Gate hit, added {reward} coins. Total now {coinCounter.CurrentCoins}");
        }
        else
        {
            Debug.LogWarning("GateRewardBehavior: CoinCounter not found in LevelContext.");
        }
    }

    public override void OnDisabled(Gate gate)
    {
        // Optional cleanup
    }

    protected override void HandleInfo(GateEffectInfo info)
    {
        // Cast to GateRewardInfo if possible
        if (info is GateRewardInfo rewardInfo)
        {
            rewardPerHit = rewardInfo.coinRewardPerHit;
        }
    }
}