using System.Collections;
using UnityEngine;

public class CoinDropAndFly : MonoBehaviour,IGateValueReaction
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinCount = 5;
    [SerializeField] private float dropForce = 3f;
    [SerializeField] private float delayBeforeFly = 1.5f;
    [SerializeField] private float flyDuration = 0.8f;
    [SerializeField] private AnimationCurve flyCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Camera mainCam;


    private IEnumerator SpawnCoins()
    {
        for (int i = 0; i < coinCount; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);

            // Add physics for drop
            Rigidbody rb = coin.AddComponent<Rigidbody>();
            rb.AddForce(Random.insideUnitSphere * dropForce, ForceMode.Impulse);

            // Wait a bit before next coin
            yield return new WaitForSeconds(0.1f);

            // Start fly coroutine after delay
            StartCoroutine(FlyCoinToUI(coin));
        }
    }

    private IEnumerator FlyCoinToUI(GameObject coin)
    {
        yield return new WaitForSeconds(delayBeforeFly);

        Rigidbody rb = coin.GetComponent<Rigidbody>();
        if (rb != null) Destroy(rb); // disable physics

        Vector3 startPos = coin.transform.position;

        // Choose top-left or top-right in screen space
        Vector3 screenTarget = new Vector3(0f, Screen.height, 0f); // top-left
                                                                   // Vector3 screenTarget = new Vector3(Screen.width, Screen.height, 0f); // top-right

        // Convert to world point, but preserve Z from startPos
        Vector3 endPos = mainCam.ScreenToWorldPoint(screenTarget);
        endPos.z = startPos.z; // 🔑 keep original depth

        float time = 0f;
        while (time < flyDuration)
        {
            time += Time.deltaTime;
            float t = flyCurve.Evaluate(time / flyDuration);
            coin.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        coin.transform.position = endPos;
        Destroy(coin); // optional: remove coin after reaching UI
    }
    public void OnGateValueChanged(int value)
    {
        if (value <= 0)
        {
            mainCam = Camera.main;
            StartCoroutine(SpawnCoins());
        }
    }
}