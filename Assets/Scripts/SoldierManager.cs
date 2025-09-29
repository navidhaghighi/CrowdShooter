using System.Collections.Generic;
using UnityEngine;

public class SoldierManager : MonoBehaviour
{
    public GameObject soldierPrefab;
    public Transform formationRoot; // Assign in Inspector
    public int columns = 5;
    public float spacing = 1.2f;

    private List<Transform> soldiers = new List<Transform>();

    public void ClearAll()
    {
        foreach (Transform soldier in soldiers)
        {
            if (soldier != null)
                Destroy(soldier.gameObject);
        }
        soldiers.Clear();
    }

    public void AddUnits(int count)
    {
        for (int i = 0; i < count; i++)
        {
            int index = soldiers.Count;
            int row = index / columns;
            int col = index % columns;

            Vector3 localOffset = new Vector3((col - columns / 2f) * spacing, 0f, -row * spacing);
            GameObject soldier = Instantiate(soldierPrefab, formationRoot);
            soldier.transform.localPosition = localOffset;
            soldier.transform.forward = formationRoot.forward;

            soldiers.Add(soldier.transform);
        }
    }

    public void RemoveUnits(int count)
    {
        int removeCount = Mathf.Min(count, soldiers.Count);
        for (int i = 0; i < removeCount; i++)
        {
            Transform soldier = soldiers[soldiers.Count - 1];
            if (soldier != null)
                Destroy(soldier.gameObject);
            soldiers.RemoveAt(soldiers.Count - 1);
        }
    }

    public List<Transform> GetAllSoldiers()
    {
        return soldiers;
    }
}
