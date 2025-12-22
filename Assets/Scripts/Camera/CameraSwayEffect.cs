using UnityEngine;

public class CameraSwayEffect : MonoBehaviour
{
    [Header("Target Provider")]
    public CameraTargetProvider targetProvider;

    [Header("Movement Settings")]
    public float followStrength = 1.5f;
    public float followSpeed = 3f;
    public float maxOffset = 2f;

    private Vector3 lastTargetPosition;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        if (targetProvider != null && targetProvider.GetTarget() != null)
            lastTargetPosition = targetProvider.GetTarget().position;
    }

    void LateUpdate()
    {
        if (targetProvider == null) return;

        Transform target = targetProvider.GetTarget();
        if (target == null) return;

        // 🧠 Compute horizontal offset based on target movement
        float deltaX = target.position.x - lastTargetPosition.x;
        float desiredOffsetX = Mathf.Clamp(deltaX * followStrength, -maxOffset, maxOffset);

        // 🌀 Smoothly move camera toward target offset
        Vector3 targetPosition = transform.position + new Vector3(desiredOffsetX, 0f, 0f);
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, 1f / followSpeed);

        lastTargetPosition = target.position;
    }
}