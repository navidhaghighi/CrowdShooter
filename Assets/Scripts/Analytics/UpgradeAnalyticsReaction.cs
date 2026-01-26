using UnityEngine;

public class UpgradeAnalyticsReaction : MonoBehaviour,IAttackUpgradeReaction,IDefenseUpgradeReaction,IBankedSoldiersChangedReaction
{
    public void OnAttackInitialized(int level)
    {
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {

        FirebaseManager.LogEvent("attack_upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "attack_level", newLevel }
            });

    }

    public void OnBankedSoldiersChanged(int newCount)
    {
        FirebaseManager.LogEvent("soldier_count", new System.Collections.Generic.Dictionary<string, object>
            {
                { "soldier_count", newCount }
            });
    }

    public void OnDefenseInitialized(int level)
    {
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {

        FirebaseManager.LogEvent("defense_upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "defense_level", newLevel }
            });

    }

    public void OnSoldiersInitialized(int initialCount)
    {

    }
}
