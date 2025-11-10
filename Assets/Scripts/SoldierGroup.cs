using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SoldierGroup
{
    public int totalSoldiers;
    public List<Soldier> visualSoldiers = new();
    public int maxVisualCount = 12;
    private Queue<Soldier> hiddenSoldiers = new();

    public float DamageMultiplier => Mathf.Max(1f, totalSoldiers / (float)Mathf.Max(1, visualSoldiers.Count));

    public void SetTotal(int count)
    {
        totalSoldiers = count;
    }

    public void AddToTotal(int count)
    {
        totalSoldiers += count;
    }
    public void RemoveSoldier(Soldier soldier)
    {
        totalSoldiers = Mathf.Max(0, totalSoldiers - 1);

        if (visualSoldiers.Remove(soldier))
        {
            soldier.HideVisual();

            if (hiddenSoldiers.Count > 0)
            {
                Soldier next = hiddenSoldiers.Dequeue();
                visualSoldiers.Add(next);
                next.ShowVisual();
            }
        }
        else
        {
            hiddenSoldiers = new Queue<Soldier>(hiddenSoldiers.Where(s => s != soldier));
        }
    }





    public void RegisterVisual(Soldier soldier)
    {
        if (visualSoldiers.Count < maxVisualCount)
        {
            visualSoldiers.Add(soldier);
            soldier.ShowVisual();
        }
        else
        {
            soldier.HideVisual();
            hiddenSoldiers.Enqueue(soldier);
        }
    }


    public void Clear()
    {
        totalSoldiers = 0;
        visualSoldiers.Clear();
    }

}
