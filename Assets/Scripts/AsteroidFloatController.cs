using UnityEngine;

public class AsteroidFloatController : MonoBehaviour
{
    [Header("Platform Reference")]
    [SerializeField] private Transform platformCenter;

    [Header("Asteroids to control")]
    [SerializeField] private Transform[] asteroids;

    [Header("Spawn Settings")]
    [SerializeField] private Vector3 spawnBounds = new Vector3(10f, 5f, 20f); // spread around platform
    [SerializeField] private float avoidRadius = 2f; // avoid spawning directly above platform

    [Header("Floating Settings")]
    [SerializeField] private float floatAmplitude = 1.5f; // how far up/down they bob
    [SerializeField] private float floatFrequency = 1f;   // how fast they bob

    [Header("Movement Settings")]
    [SerializeField] private Vector3 driftDirection = new Vector3(0f, 0f, -1f);
    [SerializeField] private float driftSpeed = 0.5f;

    [Header("Rotation Settings")]
    [SerializeField] private Vector2 rotationSpeedRange = new Vector2(5f, 20f);

    private Vector3[] rotationSpeeds;
    private float[] baseY; // store each asteroid’s starting Y

    private void Start()
    {
        rotationSpeeds = new Vector3[asteroids.Length];
        baseY = new float[asteroids.Length];

        for (int i = 0; i < asteroids.Length; i++)
        {
            if (asteroids[i] == null) continue;

            // Random offset around platform, avoiding overlap
            Vector3 offset;
            do
            {
                offset = new Vector3(
                    Random.Range(-spawnBounds.x, spawnBounds.x),
                    Random.Range(-spawnBounds.y, spawnBounds.y),
                    Random.Range(-spawnBounds.z, spawnBounds.z)
                );
            }
            while (Mathf.Abs(offset.x) < avoidRadius && Mathf.Abs(offset.y) < avoidRadius);

            asteroids[i].position = platformCenter.position + offset;
            asteroids[i].rotation = Random.rotation;

            // Store base Y for floating
            baseY[i] = asteroids[i].position.y;

            // Random rotation speed
            rotationSpeeds[i] = new Vector3(
                Random.Range(rotationSpeedRange.x, rotationSpeedRange.y),
                Random.Range(rotationSpeedRange.x, rotationSpeedRange.y),
                Random.Range(rotationSpeedRange.x, rotationSpeedRange.y)
            );
        }
    }

    private void Update()
    {
        for (int i = 0; i < asteroids.Length; i++)
        {
            if (asteroids[i] == null) continue;

            // Bobbing float motion (sin wave)
            float newY = baseY[i] + Mathf.Sin(Time.time * floatFrequency + i) * floatAmplitude;

            // Apply drift + floating
            Vector3 drift = driftDirection.normalized * driftSpeed * Time.deltaTime;
            asteroids[i].position += drift;
            asteroids[i].position = new Vector3(asteroids[i].position.x, newY, asteroids[i].position.z);

            // Rotate asteroid
            asteroids[i].Rotate(rotationSpeeds[i] * Time.deltaTime, Space.Self);
        }
    }
}