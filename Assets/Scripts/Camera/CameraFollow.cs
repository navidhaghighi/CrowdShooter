using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Provider")]
    public CameraTargetProvider targetProvider;

    [Header("Follow Settings")]
    public float followSpeed = 2f;
    public Vector3 offset = new Vector3(10f, 10f, -10f);
    public float horizontalBiasStrength = 0.0001f; // how far camera shifts left/right

    [Header("Axis Control")]
    public bool followX = true;
    public bool followY = false;
    public bool followZ = false;

    private Vector3 velocity = Vector3.zero;
    private Vector3 lastTargetPosition;

    void LateUpdate()
    {
        if (targetProvider == null) return;

        Transform target = targetProvider.GetTarget();
        if (target == null) return;

        Vector3 desiredPosition = transform.position;

        // 🧠 Calculate movement direction
        Vector3 movementDelta = target.position - lastTargetPosition;
        float horizontalBias = Mathf.Clamp(movementDelta.x, -1f, 1f) * horizontalBiasStrength;

        if (followX)
            desiredPosition.x = target.position.x + offset.x + horizontalBias;

        if (followY)
            desiredPosition.y = target.position.y + offset.y;

        if (followZ)
            desiredPosition.z = target.position.z + offset.z;

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, 1f / followSpeed);
        lastTargetPosition = target.position;
    }
}
