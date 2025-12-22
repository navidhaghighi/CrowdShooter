using UnityEngine;
using DG.Tweening;
using TMPro;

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
    [SerializeField] private float labelPadding = 0.1f; // space to keep around label inside quad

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
            posHitCounter += amount;

            while (posHitCounter >= requiredHits)
            {
                posHitCounter -= requiredHits;
                float beforePos = posWidth, beforeNeg = negWidth;
                ApplyGrowth(ref posWidth, ref negWidth);
            }
        }
        else if (gate == negativeGate)
        {
            negHitCounter += amount;

            while (negHitCounter >= requiredHits)
            {
                negHitCounter -= requiredHits;
                float beforeNeg = negWidth, beforePos = posWidth;
                ApplyGrowth(ref negWidth, ref posWidth);
            }
        }
        else
        {
        }

        // Keep total width equal to lane width
        float correction = laneWidth - (posWidth + negWidth);
        float posBefore = posWidth, negBefore = negWidth;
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
        // Positive anchored to leftmost, grows inward (right)
        if (positiveQuad != null)
        {
            float width = Mathf.Max(0f, posWidth);
            float leftX = leftmost;
            float rightX = leftmost + width;
            FitQuad(positiveQuad, leftX, rightX, "POS");
        }

        // Negative anchored to rightmost, grows inward (left)
        if (negativeQuad != null)
        {
            float width = Mathf.Max(0f, negWidth);
            float rightX = rightmost;
            float leftX = rightmost - width;
            FitQuad(negativeQuad, leftX, rightX, "NEG");
        }

        // Center labels and toggle visibility based on quad width
        CenterAndToggleLabel(positiveQuad, positiveLabel, "POS");
        CenterAndToggleLabel(negativeQuad, negativeLabel, "NEG");
    }

    private void FitQuad(Transform quad, float leftX, float rightX, string tag)
    {
        float width = rightX - leftX;
        float center = (leftX + rightX) * 0.5f;

        Vector3 centerWorld = new Vector3(center, quad.position.y, quad.position.z);
        Vector3 centerLocal = quad.parent != null ? quad.parent.InverseTransformPoint(centerWorld) : centerWorld;

        float prev = quad.localScale.x;

        quad.DOKill();
        quad.DOScaleX(width, lerpDuration).SetEase(Ease.OutQuad);
        quad.DOLocalMoveX(centerLocal.x, lerpDuration).SetEase(Ease.OutQuad);

    }

    private void CenterAndToggleLabel(Transform quad, TextMeshPro label, string tag)
    {
        if (quad == null || label == null) return;

        // Center the label at quad center (no scaling)
        label.transform.position = quad.position;

        // Measure label width in world space
        bool hasRenderer = label.TryGetComponent<Renderer>(out var r) && r != null;
        float labelWorldWidth = hasRenderer ? r.bounds.size.x : 0f;
        float quadWorldWidth = quad.localScale.x; // X scale maps to width along local right

        // Toggle visibility: disable if label wider than quad minus padding
        bool fits = (labelWorldWidth + (labelPadding * 2f)) <= quadWorldWidth;

        if (label.gameObject.activeSelf != fits)
            label.gameObject.SetActive(fits);

    }

    public override void OnDisabled(Gate gate)
    {
        //both gates need to be disabled when one of them is activated.(disabled also means the gate is activated , when gates do their job i deactivated them)
        TargetingSystem2D.UnregisterTarget(positiveGate);
        TargetingSystem2D.UnregisterTarget(negativeGate);

        gameObject.SetActive(false);
    }
}