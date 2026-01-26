using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CoinRewardSpawner : MonoBehaviour
{
    [Header("Prefabs & References")]
    [SerializeField] private ParticleSystem coinParticles;   // Particle effect prefab
    [SerializeField] private GameObject coinPrefab2D;        // 2D UI coin prefab
    [SerializeField] private RectTransform coinPanel;        // Target panel in UI (top right)
    [SerializeField] private Canvas uiCanvas;                // Reference to UI canvas

    [Header("Settings")]
    [SerializeField] private float particleDuration = 1f;    // How long particles play
    [SerializeField] private float uiCoinTravelTime = 0.6f;  // Travel time to target
    [SerializeField] private float scatterRadius = 50f;      // Initial scatter offset
    [SerializeField] private int poolSize = 20;              // Initial pool size
    private Coroutine punchRoutine;
    private Vector3 panelOriginalScale;

    private readonly Queue<GameObject> coinPool = new();

    void Awake()
    {
        panelOriginalScale = coinPanel.localScale;
        WarmPool();
    }


    private IEnumerator PunchCoinPanel()
    {
        // Cancel any ongoing punch
        if (punchRoutine != null)
            StopCoroutine(punchRoutine);

        punchRoutine = StartCoroutine(PunchRoutine());
        yield return punchRoutine;
    }

    private IEnumerator PunchRoutine()
    {
        Vector3 punchScale = panelOriginalScale * 1.2f;
        float duration = 0.2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float curve = Mathf.Sin(t / duration * Mathf.PI); // up then down
            coinPanel.localScale = Vector3.Lerp(panelOriginalScale, punchScale, curve);
            yield return null;
        }

        coinPanel.localScale = panelOriginalScale;
        punchRoutine = null;
    }


    private void WarmPool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var coin = Instantiate(coinPrefab2D, uiCanvas.transform);
            coin.SetActive(false);
            coinPool.Enqueue(coin);
        }
    }

    private GameObject GetCoin()
    {
        if (coinPool.Count == 0)
        {
            var coin = Instantiate(coinPrefab2D, uiCanvas.transform);
            coin.SetActive(false);
            return coin;
        }

        var obj = coinPool.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    private void ReturnCoin(GameObject coin)
    {
        coin.SetActive(false);
        coinPool.Enqueue(coin);
    }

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

        yield return null;

        // Step 2: Spawn scattered 2D coins
        Vector3 screenPos = Camera.main.WorldToScreenPoint(herdPosition);

        // Limit to pool size
        int coinsToSpawn = Mathf.Min(rewardAmount, poolSize);

        // Each coin can represent multiple reward units if rewardAmount > poolSize
        int valuePerCoin = Mathf.CeilToInt((float)rewardAmount / coinsToSpawn);

        for (int i = 0; i < coinsToSpawn; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-scatterRadius, scatterRadius),
                Random.Range(-scatterRadius, scatterRadius),
                0f
            );

            GameObject coin2D = GetCoin();
            coin2D.transform.position = screenPos + offset;

            // Optional: stagger start times for natural feel
            yield return new WaitForSeconds(0.05f);

            StartCoroutine(MoveToTarget(coin2D.transform, coinPanel.position, uiCoinTravelTime, coin2D));

            // TODO: If you want to update currency by coin value, add:
            // AddCurrency(valuePerCoin);
        }

        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }

    private IEnumerator MoveToTarget(Transform obj, Vector3 target, float duration, GameObject coin)
    {
        Vector3 start = obj.position;
        float t = 0;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float curve = Mathf.SmoothStep(0f, 1f, t); // ease-in/out
            obj.position = Vector3.Lerp(start, target, curve);
            yield return null;
        }

        ReturnCoin(coin); // back to pool instead of destroy
        StartCoroutine(PunchCoinPanel()); // punch the coin panel
    }
}