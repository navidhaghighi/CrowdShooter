using UnityEngine;

public class SatelliteFloat : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float floatDistance = 0.2f;
    public float swaySpeed = 0.5f;
    public float swayDistance = 0.1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Bobbing up and down
        float newY = Mathf.Sin(Time.time * floatSpeed) * floatDistance;
        // Swaying left and right
        float newX = Mathf.Cos(Time.time * swaySpeed) * swayDistance;

        transform.localPosition = startPos + new Vector3(newX, newY, 0);
    }
}