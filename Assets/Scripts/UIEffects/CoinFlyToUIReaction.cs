using System.Collections;
using UnityEngine;

public class CoinFlyToUIReaction : MonoBehaviour, IGateValueReaction
{
    [SerializeField] private Transform coinVisual; // The 3D coin object to animate
    [SerializeField] private float flyDuration = 0.6f;
    [SerializeField] private AnimationCurve flyCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private bool hasTriggered = false;

    public void OnGateValueChanged(int value)
    {
        if (!hasTriggered && value <= 0)
        {
            hasTriggered = true;
            StartCoroutine(AnimateCoinFly());
        }
    }

    private IEnumerator AnimateCoinFly()
    {
        if (coinVisual == null)
        {
            Debug.LogWarning("CoinFlyToUIReaction: coinVisual is missing.");
            yield break;
        }

        Vector3 startPos = coinVisual.position;

        // Convert top-left screen corner to world space
        Vector3 screenCorner = new Vector3(0f, Screen.height, Camera.main.nearClipPlane + 1f);
        Vector3 endPos = Camera.main.ScreenToWorldPoint(screenCorner);

        float time = 0f;
        while (time < flyDuration)
        {
            time += Time.deltaTime;
            float t = flyCurve.Evaluate(time / flyDuration);
            coinVisual.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        coinVisual.position = endPos;
        Destroy(coinVisual.gameObject); // optional: destroy after reaching target
    }
}