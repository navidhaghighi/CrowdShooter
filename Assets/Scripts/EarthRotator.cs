using UnityEngine;

public class EarthRotator : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f; // degrees per second

    void Update()
    {
        // Rotate around Y-axis to simulate Earth's rotation
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
    }
}