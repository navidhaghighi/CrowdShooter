using UnityEngine;
using System.Collections;

public class CoinBehavior : MonoBehaviour
{
    private Vector3 fallTarget;
    private Vector3 flyTarget;
    private float fallSpeed;
    private float flySpeed;
    private bool flyingToCorner = false;

    public void BeginFallAndFly(Vector3 fallTargetPos, float fallSpeedOverride, float flySpeedOverride)
    {
        fallTarget = fallTargetPos;
        fallSpeed = fallSpeedOverride;
        flySpeed = flySpeedOverride;

        // Convert top-left screen corner to world position
        Vector3 screenCorner = new Vector3(0f, Screen.height, Camera.main.nearClipPlane + 5f);
        flyTarget = Camera.main.ScreenToWorldPoint(screenCorner);

        StartCoroutine(FallThenFly());
    }

    private IEnumerator FallThenFly()
    {
        // Step 1: Fall to target
        while (Vector3.Distance(transform.position, fallTarget) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, fallTarget, fallSpeed * Time.deltaTime);
            yield return null;
        }

        // Step 2: Immediately fly to screen corner
        flyingToCorner = true;
    }

    void Update()
    {
        if (flyingToCorner)
        {
            transform.position = Vector3.MoveTowards(transform.position, flyTarget, flySpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, flyTarget) < 0.1f)
            {
                Destroy(gameObject); // or pool
            }
        }
    }
}
