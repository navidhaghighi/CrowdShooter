using UnityEngine;

public class UpgradeAnalyticsReaction : MonoBehaviour,IAttackUpgradeReaction,IDefenseUpgradeReaction,IBankedSoldiersChangedReaction,IIncomeUpgradeReaction
{
    public void OnAttackInitialized(int level)
    {
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {

        FirebaseManager.LogEvent("upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "upgrade_level", newLevel },
                { "upgrade_type", "Attack" }
            });

    }

    public void OnBankedSoldiersChanged(int newCount)
    {
        FirebaseManager.LogEvent("upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "upgrade_level", newCount },
                { "upgrade_type", "Soldiers" }
            });
    }

    public void OnDefenseInitialized(int level)
    {
    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {

        FirebaseManager.LogEvent("upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "upgrade_level", newLevel },
                { "upgrade_type", "Defense" }
            });

    }

    public void OnSoldiersInitialized(int initialCount)
    {

    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        FirebaseManager.LogEvent("upgrade", new System.Collections.Generic.Dictionary<string, object>
            {
                { "upgrade_level", currentLevel },
                { "upgrade_type", "Income" }
            });
    }

    public void OnIncomeInitialized(int level)
    {
    }
}
