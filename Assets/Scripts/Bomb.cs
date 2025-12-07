using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class Bomb : MonoBehaviour
{
    private bool countDownBegan = false;
    [SerializeField] private MonoBehaviour[] bombReactionSources;
    private IBombReaction[] bombReactions;

    [Header("Explosion Settings")]
    public float fuseTime = 1f;
    public float explosionRadius = 3f;
    public int explosionDamage = 3;

    private float countdownTimer = 0f;

    void Start()
    {
        bombReactions = Array.ConvertAll(bombReactionSources, x => x as IBombReaction);

        // Wait for external trigger
    }
    public void BeginCountdown()
    {
        countDownBegan = true;
        StartCoroutine(DetonateAfterDelay());

        foreach (var reaction in bombReactions)
            reaction?.OnCountdownStart(fuseTime, explosionRadius);
    }



    void Update()
    {
        if (countdownTimer < fuseTime&&countDownBegan)
        {
            countdownTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(countdownTimer / fuseTime);

            foreach (var reaction in bombReactions)
                reaction?.OnCountdownUpdate(progress);
        }
    }



    IEnumerator DetonateAfterDelay()
    {
        yield return new WaitForSeconds(fuseTime);
        Explode();
    }

    void Explode()
    {
        foreach (var reaction in bombReactions)
        {
            reaction?.OnExplode(gameObject);
        }


        var allUnits = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers();
        foreach (var unit in allUnits.ToList())
        {
            if (unit == null || unit.Dead) continue;

            float distance = Vector3.Distance(transform.position, unit.transform.position);
            if (distance <= explosionRadius)
            {
                unit.TakeDamage(explosionDamage);
            }
        }

        Destroy(gameObject);
    }
}
