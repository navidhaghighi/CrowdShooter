using UnityEngine;

public class GateValueColorResponder : MonoBehaviour, IGateValueReaction
{
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Color positiveTopColor = new Color(0.3f, 0.6f, 1f, 1f);   // light blue
    [SerializeField] private Color positiveBottomColor = new Color(0.1f, 0.2f, 0.6f, 1f); // dark blue
    [SerializeField] private Color negativeTopColor = new Color(1f, 0.3f, 0.3f, 1f);     // light red
    [SerializeField] private Color negativeBottomColor = new Color(0.6f, 0.1f, 0.1f, 1f); // dark red

    public Color CurrentGateColor { get; private set; }

    private void Start()
    {
        OnGateValueChanged(-1); // default to negative
    }

    public void OnGateValueChanged(int value)
    {
        bool isPositive = value >= 0;
        CurrentGateColor = isPositive ? positiveTopColor : negativeTopColor;

        foreach (var r in renderers)
        {
            if (r == null) continue;
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);

            // ✅ Set gradient colors for shader
            block.SetColor("_TopColor", isPositive ? positiveTopColor : negativeTopColor);
            block.SetColor("_BottomColor", isPositive ? positiveBottomColor : negativeBottomColor);

            r.SetPropertyBlock(block);
        }
    }
}
