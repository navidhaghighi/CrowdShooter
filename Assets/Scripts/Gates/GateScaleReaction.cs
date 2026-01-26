using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GateScaleReaction : GateBehaviorBase
{
    [Header("Objects to Scale")]
    public List<Transform> objectsToScale = new(); // Assign multiple objects in Inspector

    [Header("Scale Settings")]
    public float scaleDownDuration = 0.5f;   // How long the scale down takes
    public AnimationCurve scaleCurves = AnimationCurve.EaseInOut(0, 1, 1, 0); // Curve goes from 1 → 0

    private Coroutine scaleRoutine;

    public override void OnDisabled(Gate gate)
    {
        base.OnDisabled(gate);

        if (scaleRoutine != null)
            StopCoroutine(scaleRoutine);
        if(gameObject.activeInHierarchy)
            scaleRoutine = StartCoroutine(LerpScaleDown());
    }

    protected override void HandleInfo(InlineGateEffect info)
    {
        // Optional: handle extra info here
    }

    private IEnumerator LerpScaleDown()
    {
        float t = 0f;

        // Cache starting scales once
        Dictionary<Transform, Vector3> startScales = new Dictionary<Transform, Vector3>();
        foreach (var obj in objectsToScale)
        {
            if (obj != null)
                startScales[obj] = obj.localScale;
        }

        while (t < scaleDownDuration)
        {
            t += Time.deltaTime;
            float normalized = t / scaleDownDuration;
            float curveValue = scaleCurves.Evaluate(normalized);

            foreach (var kvp in startScales)
            {
                Transform obj = kvp.Key;
                Vector3 startScale = kvp.Value;
                if (obj != null)
                {
                    // Flip the Lerp arguments so curveValue=1 → startScale, curveValue=0 → zero
                    obj.localScale = Vector3.Lerp(Vector3.zero, startScale, curveValue);
                }
            }

            yield return null;
        }

        // Ensure final scale is zero
        foreach (var obj in objectsToScale)
        {
            if (obj != null)
                obj.localScale = Vector3.zero;
        }

        scaleRoutine = null;
    }
}