using UnityEngine;

public class UpgradeSFXReaction : MonoBehaviour,IAttackUpgradeReaction,IDefenseUpgradeReaction,IIncomeUpgradeReaction
{
    public void OnAttackInitialized(int level)
    {
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        PlayUgradeSFX();
    }

    public void OnDefenseInitialized(int level)
    {

    }

    public void OnDefenseUpgrade(int oldValue, int newValue, int newLevel)
    {
        PlayUgradeSFX();

    }

    public void OnIncomeInitialized(int level)
    {
    }

    public void OnIncomeUpgrade(int currentLevel)
    {
        PlayUgradeSFX();
    }

    private void PlayUgradeSFX()
    {
        SoundManager.Instance.PlaySound("upgrade", Vector3.zero);
    }
}
