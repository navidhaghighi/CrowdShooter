using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    [Header("Enemy Setup")]
    public GameObject defaultEnemyPrefab;
    public List<GameObject> activeEnemies = new List<GameObject>();
    public EnemySpawnInfo enemyData;    

    public void SpawnEnemy(SpawnInfo info, Vector3 position, Transform playerTarget)
    {
        GameObject prefabToUse = info.prefab != null ? info.prefab : defaultEnemyPrefab;
        if (prefabToUse == null)
        {
            Debug.LogWarning("EnemyManager: No enemy prefab assigned.");
            return;
        }

        GameObject obj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation);
        obj.AddComponent<Enemy>().SetTarget(playerTarget.gameObject);
        obj.GetComponent<Enemy>().SetData(enemyData);
        activeEnemies.Add(obj);
    }
}
