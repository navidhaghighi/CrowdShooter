using UnityEngine;

public class GateCoinRewardBehavior : GateBehaviorBase, IGateValueReaction
{
    private int rewardPerKill;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is GateCoinRewardGate rewardInfo)
        {
            rewardPerKill = rewardInfo.coinRewardPerHit;
        }
    }

    public void OnGateValueChanged(int value)
    {
        if (value <= 0)
        {
            // Notify CoinBank (or any IGateClearedReaction listener)
            if (CoinBank.Instance != null)
            {
                CoinBank.Instance.OnGateCleared(
                    Gate,
                    rewardPerKill,
                    transform.position
                );
            }
        }
    }
}