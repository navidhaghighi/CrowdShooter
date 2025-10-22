using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class MapHeroController : MonoBehaviour
{
    [SerializeField] private List<GameObject> heroInstances = new List<GameObject>(); // Assign heroes manually in Inspector
    public static MapHeroController Instance { get; private set; }


    private void Awake()
    {
        Instance = this;
    }
    /// <summary>
    /// Positions all heroes behind the current mission node.
    /// </summary>
    public void PositionHeroesAt(MapNode node)
    {
        if (node == null) return;

        Transform spawnPoint = node.transform.Find("HeroSpawnPoint");
        if (spawnPoint == null)
        {
            Debug.LogWarning("No HeroSpawnPoint found on node.");
            return;
        }

        for (int i = 0; i < heroInstances.Count; i++)
        {
            GameObject hero = heroInstances[i];
            if (hero == null) continue;

            Vector3 offset = new Vector3(0f, 0f, -2f - i); // Staggered behind the node
            Vector3 spawnPosition = spawnPoint.position + offset;
            hero.transform.position = spawnPosition;

            // Smooth rotation toward the node
            Vector3 direction = (node.transform.position - spawnPosition).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                hero.transform.rotation = Quaternion.Slerp(hero.transform.rotation, lookRotation, 1f); // Instant but smooth
            }

            hero.SetActive(true);
        }
    }


    /// <summary>
    /// Sends all heroes running toward the mission node.
    /// </summary>
    public void SendHeroesTo(MapNode node,Action reachedDestination)
    {
        if (node == null) return;

        Vector3 target = node.transform.position;

        foreach (GameObject hero in heroInstances)
        {
            if (hero == null) continue;
            StartCoroutine(RunToTarget(hero, target,reachedDestination));
        }
    }

    private IEnumerator RunToTarget(GameObject hero, Vector3 target, System.Action onReachedDestination)
    {
        Animator anim = hero.GetComponent<Animator>();
        if (anim != null)
            anim.SetTrigger("Run");

        while (Vector3.Distance(hero.transform.position, target) > 0.1f)
        {
            // Move toward target
            hero.transform.position = Vector3.MoveTowards(hero.transform.position, target, Time.deltaTime * 5f);

            // Rotate toward target
            Vector3 direction = (target - hero.transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                hero.transform.rotation = Quaternion.Slerp(hero.transform.rotation, lookRotation, Time.deltaTime * 5f);
            }

            yield return null;
        }

        onReachedDestination?.Invoke();

        if (anim != null)
            anim.SetTrigger("Idle");
    }

}
