using UnityEngine;

public class RotationController : MonoBehaviour
{
    public enum RotationMode
    {
        Continuous,   // spins endlessly
        PingPong      // swings back and forth
    }

    [Header("Settings")]
    public RotationMode mode = RotationMode.Continuous;
    public Vector3 axis = Vector3.forward; // default: Z axis
    public float speed = 20f;              // degrees per second
    public float maxAngle = 15f;           // used for PingPong

    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        if (mode == RotationMode.Continuous)
        {
            // Endless spin
            transform.Rotate(axis * speed * Time.deltaTime);
        }
        else if (mode == RotationMode.PingPong)
        {
            // Oscillate between -maxAngle and +maxAngle
            float angle = Mathf.PingPong(Time.time * speed, maxAngle * 2) - maxAngle;
            transform.localRotation = startRotation * Quaternion.AngleAxis(angle, axis);
        }
    }
}