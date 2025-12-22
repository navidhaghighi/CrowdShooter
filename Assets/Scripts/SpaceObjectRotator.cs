using UnityEngine;

public class SpaceObjectRotator : MonoBehaviour
{
    [SerializeField] private float minSpeed = 10f;
    [SerializeField] private float maxSpeed = 30f;

    private Vector3 rotationAxis;
    private float rotationSpeed;

    void Start()
    {
        // Pick a random axis and speed
        rotationAxis = Random.onUnitSphere; // random normalized direction
        rotationSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Rotate around the chosen axis
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.World);
    }
}