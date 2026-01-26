using UnityEngine;

public class GateCoinRewardBehavior : GateBehaviorBase, IGateValueReaction
{
    private int rewardPerKill;
    private bool rewarded;
    // Partial inputs
    private int baseRewardPerHit = -1;   // from GateCoinRewardGate
    private int rowIndex = -1;           // from InlineObstaclesGate

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is GateCoinRewardGate rewardInfo)
        {
            baseRewardPerHit = rewardInfo.coinRewardPerHit;
            ComposeReward();
        }
        else if (info is InlineObstaclesGate obstacleInfo)
        {
            // Only use rowIndex for scaling; do not touch baseRewardPerHit here
            rowIndex = Mathf.Max(0, obstacleInfo.rowIndex);
            ComposeReward();
        }
    }

    // Compose final reward without overwriting; works regardless of call order
    private void ComposeReward()
    {
        // Default factors when one part is missing:
        // - If baseRewardPerHit isn't provided yet, keep rewardPerKill as-is or use 0
        // - If rowIndex isn't provided yet, treat as row 0 (factor = 1)
        int factor = (rowIndex >= 0) ? (rowIndex + 1) : 1;

        if (baseRewardPerHit >= 0)
        {
            rewardPerKill = baseRewardPerHit * factor;
        }
        // else: do nothing yet; wait until baseRewardPerHit arrives
    }

    public void OnGateValueChanged(int value)
    {
        if (value <= 0&&rewarded ==false)
        {
            if (CoinBank.Instance != null)
            {
                CoinBank.Instance.OnGateCleared(
                    Gate,
                    rewardPerKill,
                    transform.position
                );
            }
            rewarded = true;
        }
    }
}