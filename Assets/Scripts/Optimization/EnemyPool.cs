using UnityEngine;
using System.Collections.Generic;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    private readonly Dictionary<GameObject, Queue<EnemyController>> pools = new();

    void Awake()
    {
        Instance = this;
    }

    public void WarmPool(GameObject prefab, int count)
    {
        if (prefab == null || count <= 0) return;

        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Queue<EnemyController>();

        var q = pools[prefab];
        int toCreate = Mathf.Max(0, count - q.Count);

        for (int i = 0; i < toCreate; i++)
        {
            var obj = Instantiate(prefab);
            obj.SetActive(false);
            q.Enqueue(obj.GetComponent<EnemyController>());
        }
    }

    public EnemyController GetEnemy(GameObject prefab, Vector3 localPos, Transform parent)
    {
        if (prefab == null) return null;

        if (!pools.ContainsKey(prefab) || pools[prefab].Count == 0)
            WarmPool(prefab, 1); // fallback

        var enemy = pools[prefab].Dequeue();
        enemy.transform.SetParent(parent, false);
        enemy.transform.localPosition = localPos;
        enemy.gameObject.SetActive(true);
        enemy.ResetEnemy();
        return enemy;
    }

    public void ReturnEnemy(GameObject prefab, EnemyController enemy)
    {
        if (prefab == null || enemy == null) return;
        if (!pools.ContainsKey(prefab))
            pools[prefab] = new Queue<EnemyController>();

        enemy.gameObject.SetActive(false);
        enemy.transform.SetParent(null);
        pools[prefab].Enqueue(enemy);
    }
}