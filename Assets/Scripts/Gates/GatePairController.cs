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

    [Header("SoldierSprites")]
    [SerializeField] private SpriteRenderer positiveSoldierSprite;
    [SerializeField] private SpriteRenderer negativeSoldierSprite;

    [Header("Spacing Config")]
    [SerializeField] private SpacingConfig spacingConfig;

    [Header("Animation Settings")]
    [SerializeField] private float lerpDuration = 0.25f;
    [SerializeField] private float punchScale = 0.15f;

    [Header("UI layout")]
    [SerializeField] private float horizontalPadding = 0.1f;      // extra space between label and sprite
    [SerializeField] private float minScaleFactor = 0.6f;         // clamp for label/sprite scaling
    [SerializeField] private float maxScaleFactor = 1.6f;         // clamp for label/sprite scaling
    [SerializeField] private float referenceQuadWidth = 4f;       // normalize scaling; tune to your typical gate width

    // Cache original sprite scales so sprites don’t distort
    private Vector3 positiveSpriteOriginalScale;
    private Vector3 negativeSpriteOriginalScale;

    // runtime config values
    private int requiredHits;
    private float growthFactor = 0.1f;
    private int positiveSoldiers;
    private int negativeSoldiers;

    private float laneWidth;
    private float posWidth;
    private float negWidth;
    private float leftmost;
    private float rightmost;

    private int posHitCounter = 0;
    private int negHitCounter = 0;

    protected override void HandleInfo(GateEffectInfo info)
    {
        if (info is ExpandingGateInfo expandingInfo)
        {
            requiredHits = expandingInfo.requiredHits;
            growthFactor = expandingInfo.growthFactor;
            positiveSoldiers = expandingInfo.positiveSoldiers;
            negativeSoldiers = expandingInfo.negativeSoldiers;
        }

        if (positiveLabel != null && positiveSoldiers > 0)
            positiveLabel.text = $"+{positiveSoldiers}";
        if (negativeLabel != null && negativeSoldiers > 0)
            negativeLabel.text = $"-{negativeSoldiers}";

        // Cache original sprite scales once
        if (positiveSoldierSprite != null)
            positiveSpriteOriginalScale = positiveSoldierSprite.transform.localScale;
        if (negativeSoldierSprite != null)
            negativeSpriteOriginalScale = negativeSoldierSprite.transform.localScale;

        CalculateLaneWidthFromSpacing();
        posWidth = laneWidth * 0.5f;
        negWidth = laneWidth * 0.5f;
        LayoutQuads();
    }

    public override void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (gate == positiveGate)
        {
            posHitCounter += amount;
            while (posHitCounter >= requiredHits)
            {
                posHitCounter -= requiredHits;
                ApplyGrowth(ref posWidth, ref negWidth);
            }
        }
        else if (gate == negativeGate)
        {
            negHitCounter += amount;
            while (negHitCounter >= requiredHits)
            {
                negHitCounter -= requiredHits;
                ApplyGrowth(ref negWidth, ref posWidth);
            }
        }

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

        // If no explicit reference set, default to half the lane width
        if (referenceQuadWidth <= 0f)
            referenceQuadWidth = Mathf.Max(1f, laneWidth * 0.5f);
    }

    private void LayoutQuads()
    {
        FitQuadBetweenEdges(positiveQuad, leftmost, leftmost + posWidth);
        FitQuadBetweenEdges(negativeQuad, rightmost - negWidth, rightmost);

        UpdateLabelAndSprite(
            positiveQuad,
            positiveLabel,
            positiveSoldierSprite,
            positiveSpriteOriginalScale
        );

        UpdateLabelAndSprite(
            negativeQuad,
            negativeLabel,
            negativeSoldierSprite,
            negativeSpriteOriginalScale
        );
    }

    private void FitQuadBetweenEdges(Transform quad, float leftX, float rightX)
    {
        if (quad == null) return;

        float width = rightX - leftX;
        float center = (leftX + rightX) * 0.5f;

        Vector3 targetScale = quad.localScale;
        targetScale.x = width; // only change X
        float originalY = quad.localScale.y;
        float originalZ = quad.localScale.z;

        Vector3 centerWorld = new Vector3(center, quad.position.y, quad.position.z);
        Vector3 centerLocal = quad.parent != null
            ? quad.parent.InverseTransformPoint(centerWorld)
            : centerWorld;

        Vector3 targetPos = quad.localPosition;
        targetPos.x = centerLocal.x;

        // Animate instead of snapping
        quad.DOKill();
        quad.DOScale(targetScale, lerpDuration).SetEase(Ease.OutQuad);
        quad.DOLocalMoveX(targetPos.x, lerpDuration).SetEase(Ease.OutQuad);

        // Punch only the X axis, then restore
        float punchAmount = punchScale * width;
        quad.DOScale(new Vector3(width + punchAmount, originalY, originalZ), lerpDuration * 0.25f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                quad.DOScale(new Vector3(width, originalY, originalZ), lerpDuration * 0.25f)
                    .SetEase(Ease.OutQuad);
            });
    }

    // Center both; if their bounds overlap, separate horizontally with padding.
    private void UpdateLabelAndSprite(Transform quad, TextMeshPro label, SpriteRenderer sprite, Vector3 spriteOriginalScale)
    {
        if (quad == null) return;

        float quadWidth = Mathf.Max(0.001f, quad.localScale.x);
        Vector3 center = quad.position;
        Vector3 right = quad.right;
        float quadHalf = quadWidth * 0.5f;

        // Scale factors normalized to a reference width (fixes inversion)
        float factor = Mathf.Clamp(quadWidth / referenceQuadWidth, minScaleFactor, maxScaleFactor);

        // Apply scales
        if (label != null)
        {
            label.transform.localScale = Vector3.one * factor;
        }
        if (sprite != null)
        {
            sprite.transform.localScale = spriteOriginalScale * factor;
        }

        // Get bounds (after scaling)
        float labelHalf = 0f;
        float spriteHalf = 0f;

        if (label != null && label.TryGetComponent<Renderer>(out var labelRenderer) && labelRenderer != null)
            labelHalf = labelRenderer.bounds.extents.x;

        if (sprite != null)
            spriteHalf = sprite.bounds.extents.x;

        // Start centered
        float labelX = 0f;
        float spriteX = 0f;

        // If they overlap when centered, separate horizontally
        float requiredSeparation = labelHalf + spriteHalf + horizontalPadding;
        if (requiredSeparation > 0f)
        {
            // Place label to the left, sprite to the right by half the required separation
            labelX = -requiredSeparation * 0.5f;
            spriteX = +requiredSeparation * 0.5f;

            // Clamp inside quad bounds
            labelX = Mathf.Clamp(labelX, -(quadHalf - labelHalf), +(quadHalf - labelHalf));
            spriteX = Mathf.Clamp(spriteX, -(quadHalf - spriteHalf), +(quadHalf - spriteHalf));
        }

        // Apply positions along quad's local X in world space
        if (label != null)
            label.transform.position = center + right * labelX;

        if (sprite != null)
            sprite.transform.position = center + right * spriteX;
    }
}