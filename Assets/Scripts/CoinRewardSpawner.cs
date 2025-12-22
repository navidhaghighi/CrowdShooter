using UnityEngine;
using System.Collections;

public class CoinRewardSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private ParticleSystem coinParticles; // Particle effect prefab
    [SerializeField] private GameObject coinPrefab2D;      // 2D UI coin prefab
    [SerializeField] private RectTransform coinPanel;      // target panel in UI (top right)
    [SerializeField] private Canvas uiCanvas;              // reference to UI canvas

    [Header("Settings")]
    [SerializeField] private float particleDuration = 1f;  // how long particles play
    [SerializeField] private float uiCoinTravelTime = 0.6f;

    public void SpawnCoinsAt(Vector3 herdPosition, int rewardAmount)
    {
        if (coinParticles == null || coinPrefab2D == null || coinPanel == null || uiCanvas == null) return;

        StartCoroutine(SpawnAndAnimateCoins(herdPosition, rewardAmount));
    }

    private IEnumerator SpawnAndAnimateCoins(Vector3 herdPosition, int rewardAmount)
    {
        // Step 1: Play particle effect at herd position
        ParticleSystem ps = Instantiate(coinParticles, herdPosition, Quaternion.identity);
        ps.Play();

        // Wait for particle duration before spawning 2D coins
        yield return new WaitForSeconds(particleDuration);

        // Step 2: Spawn 2D coins directly
        for (int i = 0; i < rewardAmount; i++)
        {
            // Convert world position to screen position
            Vector3 screenPos = Camera.main.WorldToScreenPoint(herdPosition);

            // Spawn 2D coin at screen position
            GameObject coin2D = Instantiate(coinPrefab2D, uiCanvas.transform);
            coin2D.transform.position = screenPos;

            // Animate to coin panel
            StartCoroutine(MoveToTarget(coin2D.transform, coinPanel.position, uiCoinTravelTime));
        }

        // Cleanup particle system after it finishes
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }

    private IEnumerator MoveToTarget(Transform obj, Vector3 target, float duration)
    {
        Vector3 start = obj.position;
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            obj.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        Destroy(obj.gameObject); // cleanup after animation
    }
}