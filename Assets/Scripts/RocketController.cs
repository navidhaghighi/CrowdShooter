using System.Collections;
using UnityEngine;

public class RocketController : MonoBehaviour
{
    [SerializeField] private Transform rocketTransform;
    [SerializeField] private ParticleSystem[] engineFlames;
    [SerializeField] private ParticleSystem smokeTrail;
    [SerializeField] private float launchHeight = 200f;
    [SerializeField] private float launchDuration = 10f;
    [SerializeField] private AnimationCurve launchCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Timing")]
    [SerializeField] private float ignitionDelay = 2f; // wait before liftoff

    public void Launch(System.Action<bool> onFinished)
    {
        StartCoroutine(LaunchRoutine(onFinished));
    }

    private IEnumerator LaunchRoutine(System.Action<bool> onFinished)
    {
        Vector3 startPos = rocketTransform.position;
        Vector3 targetPos = startPos + Vector3.up * launchHeight;

        // ✅ Play ignition effects immediately
        foreach (var engineFlame in engineFlames)
            if (engineFlame != null)
                engineFlame.Play();

        if (smokeTrail != null) smokeTrail.Play();

        // ✅ Wait before rocket starts moving
        yield return new WaitForSeconds(ignitionDelay);

        // 🚀 Now begin ascent
        float time = 0f;
        while (time < launchDuration)
        {
            float t = time / launchDuration;
            float curveT = launchCurve.Evaluate(t);
            rocketTransform.position = Vector3.Lerp(startPos, targetPos, curveT);

            time += Time.deltaTime;
            yield return null;
        }

        rocketTransform.position = targetPos;

        // Stop particles if desired
        foreach (var engineFlame in engineFlames)
            if (engineFlame != null)
                engineFlame.Stop();

        if (smokeTrail != null) smokeTrail.Stop();

        onFinished?.Invoke(true);
    }
}