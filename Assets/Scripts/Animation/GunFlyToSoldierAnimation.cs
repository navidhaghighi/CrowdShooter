using System;
using System.Collections;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Transform))]
public class GunFlyToSoldier : MonoBehaviour, IGateValueReaction,IGunArrivalNotifier
{
    [Header("Target Settings")]
    [SerializeField] private string soldierTag = "Soldier";
    [SerializeField] private float flyDuration = 2f;
    [SerializeField] private AnimationCurve flyCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Trail Settings")]
    [SerializeField] private TrailRenderer trailRenderer;       // if null, will be auto-found/created
    [SerializeField] private float trailTime = 0.35f;           // lifetime of the trail
    [SerializeField] private float trailStartWidth = 0.12f;
    [SerializeField] private float trailEndWidth = 0.02f;
    [SerializeField] private float trailMinVertexDist = 0.02f;
    [SerializeField] private bool trailWorldSpace = true;
    [SerializeField] private Material trailMaterial;            // optional: assign a simple unlit material
    [SerializeField] private Gradient trailColor = DefaultGradient();

    [Header("Test Settings")]
    [SerializeField] private Transform testTarget;              // assign for inspector testing

    private bool hasTriggered = false;
    [SerializeField]
    private GameObject pedestal;

    public void OnGateValueChanged(int value)
    {
        if (value <= 0 && !hasTriggered)
        {
            pedestal.SetActive(false);
            hasTriggered = true;
            Transform soldier = FindASoldier();
            if (soldier != null)
            {
                StartCoroutine(FlyToTargetRoutine(soldier));
            }
        }
    }

    private Transform FindASoldier()
    {
        var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers();
        if (units != null && units.Any())
            return units.First().transform;
        return null;
    }

    private Action onArrival;

    public void RegisterOnArrival(Action callback)
    {
        onArrival += callback;
    }


    [Header("Arrival FX")]
    [SerializeField] private ParticleSystem arrivalEffect; // assign in inspector

    private IEnumerator FlyToTargetRoutine(Transform target)
    {
        EnsureTrailConfigured();

        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.emitting = true;
        }

        Vector3 startPos = transform.position;
        Vector3 liftPos = startPos + Vector3.up * 1.5f; // configurable lift height
        Vector3 endPos = target.position;

        // --- Phase 1: Lift up slowly ---
        float liftDuration = flyDuration * 0.3f;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / liftDuration;
            float curveT = Mathf.SmoothStep(0, 1, t);
            transform.position = Vector3.Lerp(startPos, liftPos, curveT);
            yield return null;
        }

        // --- Phase 2: Accelerate toward soldier ---
        float flyDurationPhase = flyDuration * 0.7f;
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / flyDurationPhase;
            float curveT = flyCurve.Evaluate(t);
            transform.position = Vector3.Lerp(liftPos, endPos, curveT);
            yield return null;
        }

        if (trailRenderer != null)
            trailRenderer.emitting = false;

        // 🔥 Play arrival effect
        if (arrivalEffect != null)
        {
            arrivalEffect.transform.position = transform.position;
            arrivalEffect.Play();
        }
        else
        {
            Debug.LogWarning("[GunFlyToSoldier] No arrivalEffect assigned.");
        }

        onArrival?.Invoke(); // Notify listeners

        // 🚫 Deactivate gun after arrival
        gameObject.SetActive(false);
        // Or Destroy(gameObject); if you want it removed completely
    }

    private void EnsureTrailConfigured()
    {
        // Find or create
        if (trailRenderer == null)
        {
            trailRenderer = GetComponentInChildren<TrailRenderer>();
        }
        if (trailRenderer == null)
        {
            var go = new GameObject("GunTrail");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            trailRenderer = go.AddComponent<TrailRenderer>();
        }

        // Configure
        trailRenderer.time = trailTime;
        trailRenderer.minVertexDistance = trailMinVertexDist;
        trailRenderer.startWidth = trailStartWidth;
        trailRenderer.endWidth = trailEndWidth;
        trailRenderer.alignment = trailWorldSpace ? LineAlignment.View : LineAlignment.TransformZ;
        trailRenderer.numCornerVertices = 2;  // slight roundness
        trailRenderer.numCapVertices = 2;
        trailRenderer.generateLightingData = false;
        trailRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trailRenderer.receiveShadows = false;
        trailRenderer.autodestruct = false;

        if (trailMaterial != null) trailRenderer.material = trailMaterial;

        // Apply color gradient
        trailRenderer.colorGradient = trailColor;

        // Ensure initially off
        trailRenderer.emitting = false;
    }

    // Simple default gradient (white → fade out)
    private static Gradient DefaultGradient()
    {
        var g = new Gradient();
        g.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(new Color(1f, 1f, 1f, 1f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        return g;
    }

    // Context menu: configure trail now
    [ContextMenu("Configure Trail Renderer")]
    private void ContextConfigureTrail()
    {
        EnsureTrailConfigured();
        trailRenderer.Clear();
        Debug.Log("[GunFlyToSoldier] TrailRenderer configured and cleared.");
    }

    // Context menu: test flight to assigned test target
    [ContextMenu("Test Fly To Test Target")]
    private void ContextTestFly()
    {
        if (testTarget != null)
        {
            StartCoroutine(FlyToTargetRoutine(testTarget));
        }
        else
        {
            Debug.LogWarning("[GunFlyToSoldier] No testTarget assigned. Set it in the inspector.");
        }
    }

    // Context menu: quick trail burst without moving (visual check)
    [ContextMenu("Test Trail Burst Here")]
    private void ContextTrailBurst()
    {
        EnsureTrailConfigured();
        StartCoroutine(TrailBurstRoutine());
    }

    private IEnumerator TrailBurstRoutine()
    {
        trailRenderer.Clear();
        trailRenderer.emitting = true;
        yield return new WaitForSeconds(Mathf.Min(0.2f, trailTime));
        trailRenderer.emitting = false;
    }
}
