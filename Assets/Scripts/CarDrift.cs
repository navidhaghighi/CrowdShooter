using UnityEngine;

public class CarDrift : MonoBehaviour
{
    public float driftAmplitude = 0.1f;     // how far it drifts left/right
    public float driftSpeed = 1.5f;         // how fast it oscillates
    public float rotationAmplitude = 2f;    // how much it rotates (degrees)
    public float rotationSpeed = 1.5f;      // how fast it rotates

    private Vector3 startPos;
    private Quaternion startRot;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
    }

    void Update()
    {
        float driftOffset = Mathf.Sin(Time.time * driftSpeed) * driftAmplitude;
        float rotationOffset = Mathf.Sin(Time.time * rotationSpeed) * rotationAmplitude;

        transform.localPosition = startPos + new Vector3(driftOffset, 0f, 0f);
        transform.localRotation = startRot * Quaternion.Euler(0f, rotationOffset, 0f);
    }
}
