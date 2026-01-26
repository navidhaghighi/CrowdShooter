using UnityEngine;

public class UpgradeShowVideoAd : MonoBehaviour,
    IAttackUpgradeReaction, IDefenseUpgradeReaction, IIncomeUpgradeReaction,IBankedSoldiersChangedReaction
{
    public void OnAttackInitialized(int level) { }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        VideoAdManager.Instance.TryShowRewardedAd(
            () => { Debug.Log("Attack upgrade ad reward earned"); },
            () => { Debug.Log("Attack upgrade ad closed/skip"); }
        );
    }

    public void OnBankedSoldiersChanged(int newCount)
    {
        VideoAdManager.Instance.TryShowRewardedAd(
            () => { Debug.Log("Soldiers upgraded ad reward earned"); },
            () => { Debug.Log("Soldiers upgrade ad closed/skip"); }
        );
    }

    public void OnDefenseInitialized(int level) { }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {
        VideoAdManager.Instance.TryShowRewardedAd(
            () => { Debug.Log("Defense upgrade ad reward earned"); },
            () => { Debug.Log("Defense upgrade ad closed/skip"); }
        );
    }

    public void OnIncomeInitialized(int level) { }

    public void OnIncomeUpgrade(int currentLevel)
    {
        VideoAdManager.Instance.TryShowRewardedAd(
            () => { Debug.Log("Income upgrade ad reward earned"); },
            () => { Debug.Log("Income upgrade ad closed/skip"); }
        );
    }

    public void OnSoldiersInitialized(int initialCount)
    {
    }
}