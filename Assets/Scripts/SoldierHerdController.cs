using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SoldierHerdController : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] herdReactionSources;
    private IHerdReaction[] herdReactions;

    public float moveSpeed = 3f;
    private List<Soldier> soldiers = new();

    [Header("UI References")]
    public TextMeshProUGUI countLabel;
    public Transform labelBackgroundRoot; // ✅ root object with background + text

    void Awake()
    {
        herdReactions = System.Array.ConvertAll(herdReactionSources, x => x as IHerdReaction);
    }

    public void RegisterSoldier(Soldier soldier)
    {
        soldier.OnSoldierDied += HandleSoldierDeath;

        if (!soldiers.Contains(soldier))
        {
            soldiers.Add(soldier);
            soldier.transform.SetParent(transform);

            NotifyCountChanged(true);
            UpdateLabel();
        }
    }

    public void HandleSoldierDeath(CombatUnit soldier)
    {
        if (soldiers.Remove((Soldier)soldier))
        {
            foreach (var reaction in herdReactions)
                reaction.OnHerdCountChanged(soldiers.Count, false);

            NotifyCountChanged(false);
            UpdateLabel();
        }
    }

    public void RemoveSoldier(Soldier soldier)
    {
        if (soldiers.Remove(soldier))
        {
            NotifyCountChanged(false);
            UpdateLabel();
        }
    }

    public void RemoveBatchSoldiers(int count)
    {
        int removed = 0;
        for (int i = soldiers.Count - 1; i >= 0 && removed < count; i--)
        {
            Soldier soldier = soldiers[i];
            soldiers.RemoveAt(i);
            soldier.Die();
            removed++;
        }

        if (removed > 0)
        {
            NotifyCountChanged(false);
            UpdateLabel();
        }
    }

    private void NotifyCountChanged(bool gained)
    {
        int newCount = soldiers.Count;
        foreach (var reaction in herdReactions)
            reaction.OnHerdCountChanged(newCount, gained);
    }

    private void UpdateLabel()
    {
        if (countLabel == null || labelBackgroundRoot == null) return;

        // Update text
        countLabel.text = soldiers.Count.ToString();

        if (soldiers.Count == 0) return;

        // ✅ Find center of herd
        Vector3 center = Vector3.zero;
        foreach (var soldier in soldiers)
        {
            if (soldier != null)
                center += soldier.transform.position;
        }
        center /= soldiers.Count;

        // ✅ Move background root above herd center
        float yOffset = 3f; // tweak height
        labelBackgroundRoot.position = new Vector3(center.x, center.y + yOffset, center.z);

        // ✅ Billboard effect (optional)
        labelBackgroundRoot.rotation = Camera.main.transform.rotation;
    }

    public void Slide(float movement, float dummy = 1f)
    {
        Vector3 pos = transform.position;
        pos.x += movement;
        transform.position = pos;
    }

    public void MoveForward(float deltaTime)
    {
        Vector3 pos = transform.position;
        pos.z += moveSpeed * deltaTime;
        transform.position = pos;
    }

    public List<Soldier> GetSoldiers() => soldiers;
    public int SoldierCount => soldiers.Count;
}
