using UnityEngine;

public class SkullBobbing : MonoBehaviour
{
    [Header("Bobbing Settings")]
    public float bobHeight = 0.25f;   // How high it moves up/down
    public float bobSpeed = 2f;       // How fast it bobs
    public bool rotate = true;        // Optional: slow rotation

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Vertical bobbing using sine wave
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        // Optional slow rotation for extra menace
        if (rotate)
        {
            transform.Rotate(Vector3.forward, Mathf.Sin(Time.time) * 0.1f);
        }
    }
}
