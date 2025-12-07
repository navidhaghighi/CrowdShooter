using UnityEngine;

public class CameraWaveShake : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private float amplitude = 0.2f;   // How far the camera moves
    [SerializeField] private float frequency = 0.5f;   // Speed of the wave motion
    [SerializeField] private Vector2 direction = new Vector2(1f, 0.5f); // X/Z direction of sway

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float offsetX = Mathf.PerlinNoise(Time.time * frequency, 0f) * 2f - 1f;
        float offsetZ = Mathf.PerlinNoise(0f, Time.time * frequency) * 2f - 1f;

        Vector3 offset = new Vector3(offsetX * direction.x, 0f, offsetZ * direction.y) * amplitude;
        transform.localPosition = startPos + offset;
    }
}
