using UnityEngine;

public class CarDrift : MonoBehaviour
{
    public float driftAmplitude = 0.1f;     // how far it drifts left/right
    public float rotationAmplitude = 15f;   // peak rotation in degrees
    public int totalFrames = 100;           // total frames for full sway cycle

    private Vector3 startPos;
    private Quaternion startRot;
    private int frameCounter;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
    }

    void Update()
    {
        float t = (float)frameCounter / totalFrames; // normalized time [0,1]
        float swayFactor = Mathf.Sin(t * Mathf.PI * 2f); // full sine wave: 0 → +1 → 0 → -1 → 0

        float driftOffset = swayFactor * driftAmplitude;
        float rotationOffset = swayFactor * rotationAmplitude;

        transform.localPosition = startPos + new Vector3(driftOffset, 0f, 0f);
        transform.localRotation = startRot * Quaternion.Euler(0f, rotationOffset, 0f);

        frameCounter = (frameCounter + 1) % totalFrames;
    }
}
