using UnityEngine;
using DG.Tweening;
using TMPro;
using System.Collections;

public class GatePairBehavior : GateBehaviorBase, IGateBehavior
{
    [Header("Pair Setup")]
    [SerializeField] private Gate positiveGate;
    [SerializeField] private Gate negativeGate;

    [Header("Quad References")]
    [SerializeField] private Transform positiveQuad;
    [SerializeField] private Transform negativeQuad;

    [Header("Labels")]
    [SerializeField] private TextMeshPro positiveLabel;
    [SerializeField] private TextMeshPro negativeLabel;

    [Header("Spacing Config")]
    [SerializeField] private SpacingConfig spacingConfig;

    [Header("Animation Settings")]
    [SerializeField] private float lerpDuration = 0.25f;

    [Header("Label fit")]
    [SerializeField] private float labelPadding = 0.1f;

    // runtime config values
    private int requiredHits;
    private float growthFactor = 0.1f;
    private int positiveSoldiers;
    private int negativeSoldiers;

    // lane geometry
    private float laneWidth;
    private float posWidth;
    private float negWidth;
    private float leftmost;
    private float rightmost;

    // hit counters
    private int posHitCounter = 0;
    private int negHitCounter = 0;

    // initialization flag
    private bool initialized = false;

    protected override void HandleInfo(InlineGateEffect info)
    {
        if (info is ExpandingGateEffect expandingInfo)
        {
            requiredHits = Mathf.Max(1, expandingInfo.requiredHits);
            growthFactor = expandingInfo.growthFactor;
            positiveSoldiers = expandingInfo.positiveSoldiers;
            negativeSoldiers = expandingInfo.negativeSoldiers;
        }
        else
        {
            Debug.LogWarning("[GatePair] HandleInfo: Expected ExpandingGateEffect.");
        }

        if (positiveLabel != null && positiveSoldiers > 0) positiveLabel.text = $"+{positiveSoldiers}";
        if (negativeLabel != null && negativeSoldiers > 0) negativeLabel.text = $"-{negativeSoldiers}";

        CalculateLaneWidthFromSpacing();

        posWidth = laneWidth * 0.5f;
        negWidth = laneWidth * 0.5f;

        LayoutQuads();
        initialized = true;
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (requiredHits <= 0)
        {
            Debug.LogWarning("[GatePair] Invalid requiredHits <= 0");
            return;
        }


        if (gate == positiveGate)
        {
            posHitCounter += 1; // count shots, not damage
            if (posHitCounter >= requiredHits)
            {
                posHitCounter = 0;
                ApplyGrowth(ref posWidth, ref negWidth);
            }
        }
        else if (gate == negativeGate)
        {
            negHitCounter += 1; // count shots, not damage
            if (negHitCounter >= requiredHits)
            {
                negHitCounter = 0;
                ApplyGrowth(ref negWidth, ref posWidth);
            }
        }

        // Keep total width equal to lane width
        float correction = laneWidth - (posWidth + negWidth);
        posWidth += correction * 0.5f;
        negWidth += correction * 0.5f;

        LayoutQuads();
    }

    private void ApplyGrowth(ref float growTarget, ref float shrinkTarget)
    {
        float delta = growthFactor;
        growTarget += delta;
        shrinkTarget -= delta;

        if (growTarget > laneWidth) growTarget = laneWidth;
        if (shrinkTarget < 0f) shrinkTarget = 0f;
    }

    private void CalculateLaneWidthFromSpacing()
    {
        if (spacingConfig == null || spacingConfig.spawnSections.Count == 0)
        {
            laneWidth = 0f;
            return;
        }

        leftmost = float.MaxValue;
        rightmost = float.MinValue;

        foreach (var section in spacingConfig.spawnSections)
        {
            if (section.xRange.x < leftmost) leftmost = section.xRange.x;
            if (section.xRange.y > rightmost) rightmost = section.xRange.y;
        }

        laneWidth = rightmost - leftmost;
    }

    private void LayoutQuads()
    {
        if (positiveQuad != null)
        {
            float width = Mathf.Max(0f, posWidth);
            float leftX = leftmost;
            float rightX = leftmost + width;
            FitQuad(positiveQuad, leftX, rightX, positiveLabel);
        }

        if (negativeQuad != null)
        {
            float width = Mathf.Max(0f, negWidth);
            float rightX = rightmost;
            float leftX = rightmost - width;
            FitQuad(negativeQuad, leftX, rightX, negativeLabel);
        }
    }

    private void FitQuad(Transform quad, float leftX, float rightX, TextMeshPro label)
    {
        float width = rightX - leftX;
        float center = (leftX + rightX) * 0.5f;
        Vector3 centerWorld = new Vector3(center, quad.position.y, quad.position.z);

        if (!initialized)
        {
            // Snap immediately on first layout
            quad.localScale = new Vector3(width, quad.localScale.y, quad.localScale.z);
            quad.position = centerWorld;
        }
        else
        {
            // Animate on subsequent layouts
            quad.DOKill();
            quad.DOScaleX(width, lerpDuration).SetEase(Ease.OutQuad);
            quad.DOMoveX(centerWorld.x, lerpDuration).SetEase(Ease.OutQuad);
        }

        if (label != null)
            CenterAndToggleLabel(centerWorld, quad, label);
    }

    [SerializeField] private float scaleDuration = 0.2f;

    private Coroutine currentTween;

    public void CenterAndToggleLabel(Vector3 centerWorld, Transform quad, TextMeshPro label)
    {
        label.transform.position = centerWorld;

        var quadRenderer = quad.GetComponent<Renderer>();
        float quadWorldWidth = quadRenderer != null ? quadRenderer.bounds.size.x : quad.lossyScale.x;
        float labelWorldWidth = label.GetComponent<Renderer>().bounds.size.x;

        bool fits = (labelWorldWidth + (labelPadding * 2f)) <= quadWorldWidth;

        // Stop any existing tween
        if (currentTween != null)
            StopCoroutine(currentTween);

        // Start new tween to target scale
        float targetScale = fits ? 1f : 0f;
        currentTween = StartCoroutine(TweenScale(label.transform, targetScale, scaleDuration));
    }

    private IEnumerator TweenScale(Transform t, float target, float duration)
    {
        Vector3 start = t.localScale;
        Vector3 end = new Vector3(target, target, target);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float tNorm = Mathf.Clamp01(elapsed / duration);
            t.localScale = Vector3.Lerp(start, end, tNorm);
            yield return null;
        }

        t.localScale = end;
    }


    public override void OnDisabled(Gate gate)
    {
        TargetingSystem2D.UnregisterTarget(positiveGate);
        TargetingSystem2D.UnregisterTarget(negativeGate);
        gameObject.SetActive(false);
    }

}