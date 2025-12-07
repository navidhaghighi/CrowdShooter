using UnityEngine;

public class ExplosionUIBadgeManager : MonoBehaviour
{
    [SerializeField] private Transform badgeParent; // e.g. a Vertical Layout Group
    [SerializeField] private ExplosionUIBadge badgePrefab;

    public void ShowBadge(ExplosionFeedbackData data)
    {
        var badge = Instantiate(badgePrefab, badgeParent);
        badge.Setup(data);
    }
}
