using UnityEngine;

public class CarDepthScaler : MonoBehaviour
{
    public float baseScale = 1f;
    public float scaleFactor = 0.02f;   // how much to scale based on Z distance
    public float yLiftFactor = 0.1f;    // how much to raise Y per unit of scale
    public float referenceZ = 0f;       // Z position where scale = baseScale

    private float startY;
    private Vector3 startScale;

    void Start()
    {
        startY = transform.localPosition.y;
        startScale = transform.localScale;
    }

    void Update()
    {
        float z = transform.position.z;
        float scale = baseScale + (referenceZ - z) * scaleFactor;

        float yOffset = (scale - baseScale) * yLiftFactor;
        Vector3 liftedPos = new Vector3(transform.localPosition.x, startY + yOffset, transform.localPosition.z);

        transform.localScale = Vector3.one * scale;
        transform.localPosition = liftedPos;
    }
}
