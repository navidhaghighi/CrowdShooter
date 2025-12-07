using System;
using UnityEngine;

[Serializable]
public class HitRateLimiter
{
    public float intervalSeconds = 0.2f;   // rolling window size
    public int maxHitsPerInterval = 3;     // allowed hits per interval

    private float tokens;                  // current available hits
    private float lastUpdateTime;

    public void Configure(int maxHits, float interval)
    {
        maxHitsPerInterval = Mathf.Max(1, maxHits);
        intervalSeconds = Mathf.Max(0.01f, interval);
        tokens = maxHitsPerInterval;
        lastUpdateTime = Time.time;
    }

    // Returns true if hit is accepted (consumes a token), false if throttled
    public bool TryConsume()
    {
        // Refill tokens over time at a steady rate
        float now = Time.time;
        float dt = now - lastUpdateTime;
        lastUpdateTime = now;

        float refillRate = maxHitsPerInterval / intervalSeconds; // tokens per second
        tokens = Mathf.Min(maxHitsPerInterval, tokens + dt * refillRate);

        if (tokens >= 1f)
        {
            tokens -= 1f;
            return true;
        }

        return false;
    }

    // Optional: how full is bucket (0..1)
    public float Fill01() => Mathf.Clamp01(tokens / maxHitsPerInterval);
}
