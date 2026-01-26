using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DistanceCullingManager : MonoBehaviour
{

    public static DistanceCullingManager Instance;
    public Transform player;
    public float maxDistance = 50f;
    private readonly List<EnemyController> enemies = new();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterEnemy(EnemyController enemy)
    {
        if (!enemies.Contains(enemy))
            enemies.Add(enemy);
    }

    public void UnregisterEnemy(EnemyController enemy)
    {
        enemies.Remove(enemy);
    }

    void Update()
    {
        float sqrMaxDist = maxDistance * maxDistance;

        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;

            float dist = (player.position - enemy.transform.position).sqrMagnitude;
            bool shouldBeActive = dist < sqrMaxDist;
            if(shouldBeActive)
                StartCoroutine(LerpScale(enemy.transform));
            else
                enemy.transform.localScale = Vector3.zero;


            for (int i = 0; i < enemy.transform.childCount; i++)
                {
                    var child = enemy.transform.GetChild(i);
                    if (child == null) continue;

                    if (shouldBeActive && !child.gameObject.activeSelf)
                    {
                        // Activate child and start scale-up
                        child.gameObject.SetActive(true);
                    }
                    else if (!shouldBeActive && child.gameObject.activeSelf)
                    {
                        // Deactivate child immediately
                        child.gameObject.SetActive(false);
                    }
                }
        }
    }

    private IEnumerator LerpScale(Transform target)
    {
        float duration = 0.25f;
        float time = 0f;
        if (target.localScale.magnitude > 0f)
        {
            // scale is non-zero
            yield break;

        }

        while (time < duration)
        {
            target.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        target.localScale = Vector3.one;
    }
}