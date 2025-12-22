using UnityEngine;

public class GatePairAligner : MonoBehaviour, IGateBehavior
{
    [SerializeField] private Transform positiveQuad;
    [SerializeField] private Transform negativeQuad;
    [SerializeField] private Transform positiveLeftEdge;
    [SerializeField] private Transform positiveRightEdge;
    [SerializeField] private Transform negativeLeftEdge;
    [SerializeField] private Transform negativeRightEdge;

    private bool _active;

    public void OnInitialize(Gate gate, InlineGateEffect info)
    {
        _active = true;
        AlignAll();
    }

    public void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        // No need for coroutine anymore
        _active = true;
    }

    void LateUpdate()
    {
        if (!_active) return;
        AlignAll();
    }

    private void AlignAll()
    {
        AlignEdges(positiveQuad, positiveLeftEdge, positiveRightEdge);
        AlignEdges(negativeQuad, negativeLeftEdge, negativeRightEdge);
    }

    private void AlignEdges(Transform quad, Transform leftEdge, Transform rightEdge)
    {
        if (quad == null || leftEdge == null || rightEdge == null) return;

        float halfWidth = quad.localScale.x * 0.5f;
        Vector3 center = quad.position;

        leftEdge.position = center + quad.right * -halfWidth;
        rightEdge.position = center + quad.right * halfWidth;
    }

    public void OnDisabled(Gate gate)
    {
        _active = false;
    }
}