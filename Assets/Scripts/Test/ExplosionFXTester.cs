using UnityEngine;
using System.Collections.Generic;

public class ExplosionFXTester : MonoBehaviour
{
    [Header("FX Settings")]
    [SerializeField] private StylizedExplosionFX explosionFX;
    [SerializeField] private ExplosionUIBadgePool badgePool;
    [SerializeField] private SpriteRenderer radiusIndicator;
    [SerializeField] private float testRadius = 3f;
    [SerializeField] private KeyCode triggerKey = KeyCode.Space;
    [SerializeField] private KeyCode positiveTriggerKey = KeyCode.K; // new key

    private bool isExploding = false;

    void Start()
    {
        if (radiusIndicator != null && radiusIndicator.sprite != null)
        {
            float spriteWorldSize = radiusIndicator.sprite.bounds.size.x;
            float scaleFactor = (testRadius * 2f) / spriteWorldSize;
            radiusIndicator.transform.localScale = new Vector3(scaleFactor, scaleFactor, 1f);

            radiusIndicator.enabled = false;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(triggerKey) && !isExploding)
        {
            TriggerExplosion();
        }

        if (Input.GetKeyDown(positiveTriggerKey) && !isExploding)
        {
            TriggerPositiveExplosion();
        }
    }

    private void TriggerExplosion()
    {
        isExploding = true;

        if (explosionFX == null)
        {
            Debug.LogWarning("[ExplosionFXTester] No explosion FX assigned.");
            return;
        }

        ExplosionFeedbackData data = new ExplosionFeedbackData
        {
            enemiesKilled = 0,
            soldiersGained = 0,

            sourceBarrelCount = 1,
            worldPosition = transform.position,
            sourceTag = "Tester",
            explosionRadius = testRadius
        };

        explosionFX.OnExplosionFeedback(data);

        GameObject[] soldiers = GameObject.FindGameObjectsWithTag("Soldier");
        List<SoldierExplosionTest> affected = new List<SoldierExplosionTest>();

        foreach (var soldier in soldiers)
        {
            float distance = Vector3.Distance(transform.position, soldier.transform.position);
            if (distance <= testRadius)
            {
                var feedback = soldier.GetComponent<SoldierExplosionTest>();
                if (feedback != null)
                {
                    affected.Add(feedback);
                    feedback.ReactToExplosion(data);
                }
            }
        }

        if (affected.Count > 0 && badgePool != null)
        {
            data.enemiesKilled = affected.Count;
            badgePool.ShowBadge(data);
            Debug.Log($"[ExplosionFXTester] {affected.Count} soldiers hurt, badge shown once.");
        }

        isExploding = false;
    }

    private void TriggerPositiveExplosion()
    {
        isExploding = true;

        if (explosionFX == null)
        {
            Debug.LogWarning("[ExplosionFXTester] No explosion FX assigned.");
            return;
        }

        ExplosionFeedbackData data = new ExplosionFeedbackData
        {
            enemiesKilled = 0,
            soldiersGained = 0,
            sourceBarrelCount = 1,
            worldPosition = transform.position,
            sourceTag = "TesterPositive",
            explosionRadius = testRadius
        };

        // play positive FX
        explosionFX.OnExplosionFeedback(data);

        // only hurt enemies (tagged "Enemy")
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<SoldierExplosionTest> affected = new List<SoldierExplosionTest>();

        foreach (var enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance <= testRadius)
            {
                var feedback = enemy.GetComponent<SoldierExplosionTest>();
                if (feedback != null)
                {
                    affected.Add(feedback);
                    feedback.ReactToExplosion(data);
                }
            }
        }

        if (affected.Count > 0 && badgePool != null)
        {
            data.soldiersGained = affected.Count; // mark as positive gain
            badgePool.ShowPositiveBadge(data);    // you’ll need to implement this
            Debug.Log($"[ExplosionFXTester] {affected.Count} enemies hurt, positive badge shown.");
        }

        isExploding = false;
    }

}
