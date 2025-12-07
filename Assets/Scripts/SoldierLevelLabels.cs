using TMPro;
using UnityEngine;

public class SoldierLevelLabels : MonoBehaviour, IAttackLevelChangedReaction,IDefenseLevelChangedReaction
{
    public TextMeshProUGUI attackLevelLabel;
    public TextMeshProUGUI defenseLevelLabel;
    public void OnAttackLevelChanged(int newLevel)
    {
        attackLevelLabel.text = "Level: " + newLevel;
    }

    public void OnDefenseLevelChanged(int newLevel)
    {
        defenseLevelLabel.text = "Level: " + newLevel;

    }
}
