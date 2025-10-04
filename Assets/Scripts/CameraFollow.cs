using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target; // Assign formationRoot here

    [Header("Follow Settings")]
    public float followSpeed = 2f;
    public Vector3 offset = new Vector3(0f, 10f, -10f); // Camera height and depth

    [Header("Axis Control")]
    public bool followX = true;
    public bool followY = false;
    public bool followZ = false;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = transform.position;

        if (followX) desiredPosition.x = target.position.x + offset.x;
        if (followY) desiredPosition.y = target.position.y + offset.y;
        if (followZ) desiredPosition.z = target.position.z + offset.z;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / followSpeed);
    }
}
