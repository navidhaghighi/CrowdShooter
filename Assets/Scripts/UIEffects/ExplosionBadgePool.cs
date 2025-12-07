using UnityEngine;
using System.Collections.Generic;

public class ExplosionUIBadgePool : MonoBehaviour
{
    [SerializeField] private ExplosionUIBadge badgePrefab;
    [SerializeField] private Transform badgeParent;
    [SerializeField] private int poolSize = 5;
    [SerializeField] private Vector3[] slotPositions;

    private List<ExplosionUIBadge> activeBadges = new List<ExplosionUIBadge>();
    private Queue<ExplosionUIBadge> freeBadges = new Queue<ExplosionUIBadge>();

    void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var badge = Instantiate(badgePrefab, badgeParent);
            badge.gameObject.SetActive(false);
            badge.Initialize(this);
            freeBadges.Enqueue(badge);
        }
    }

    public void ShowBadge(ExplosionFeedbackData data)
    {
        SpawnBadge(data);
    }

    // ✅ New method for positive explosions
    public void ShowPositiveBadge(ExplosionFeedbackData data)
    {
        // You can customize the data here if needed
        // For example, mark it as positive or change badge color
        data.sourceTag = "PositiveExplosion";

        SpawnBadge(data);
    }

    private void SpawnBadge(ExplosionFeedbackData data)
    {
        ExplosionUIBadge badge = null;

        // Reuse from free queue if available
        if (freeBadges.Count > 0)
        {
            badge = freeBadges.Dequeue();
        }
        else
        {
            // Expand pool only if absolutely necessary
            badge = Instantiate(badgePrefab, badgeParent);
            badge.Initialize(this);
        }

        // Shift existing badges up
        for (int i = activeBadges.Count - 1; i >= 0; i--)
        {
            int newSlot = i + 1;
            if (newSlot < slotPositions.Length)
                activeBadges[i].transform.localPosition = slotPositions[newSlot];
            else
                activeBadges[i].ForceFadeOut();
        }

        // Place new badge in slot 0
        badge.transform.localPosition = slotPositions[0];
        badge.Setup(data);
        activeBadges.Insert(0, badge);
    }

    // Called by badge when it finishes fading
    public void RecycleBadge(ExplosionUIBadge badge)
    {
        activeBadges.Remove(badge);
        freeBadges.Enqueue(badge);
    }
}
