using UnityEngine;
using System.Collections;

public class CoinRainSpawner : MonoBehaviour, ILevelEvents
{
    [Header("Coin Settings")]
    public GameObject coinPrefab;
    public int coinCount = 30;
    public float dropInterval = 0.1f;

    [Header("Motion Settings")]
    public float fallSpeed = 20f;
    public float flySpeed = 15f;

    [Header("Transforms")]
    public Transform coinStartTransform;     // ✅ Where coins spawn from
    public Transform coinFallTargetTransform; // ✅ Where coins fall to

    public void OnLevelFailed(LevelData level) { }

    public void OnLevelWon(LevelData level)
    {
        StartCoroutine(SpawnCoinRoutine());
    }

    private IEnumerator SpawnCoinRoutine()
    {
        yield return new WaitForSeconds(1f);
        StartCoinRain();
    }

    [ContextMenu("Start Coin Rain")]
    public void StartCoinRain()
    {
        StartCoroutine(SpawnCoinsSequentially());
    }

    private IEnumerator SpawnCoinsSequentially()
    {
        for (int i = 0; i < coinCount; i++)
        {
            Vector3 spawnPos = coinStartTransform != null
                ? coinStartTransform.position
                : new Vector3(Random.Range(-5f, 5f), 10f, 0f);

            GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            CoinBehavior coinScript = coin.GetComponent<CoinBehavior>();
            if (coinScript != null && coinFallTargetTransform != null)
            {
                coinScript.BeginFallAndFly(coinFallTargetTransform.position, fallSpeed, flySpeed);
            }

            yield return new WaitForSeconds(dropInterval);
        }
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnStartSequenceEnded()
    {
        throw new System.NotImplementedException();
    }

    public void OnStartSequenceBegan()
    {
        throw new System.NotImplementedException();
    }
}
