using UnityEngine;

public class CameraSwayEffect : MonoBehaviour
{
    [Header("Target Provider")]
    public CameraTargetProvider targetProvider;

    [Header("Sway Settings")]
    public float swayAmount = 1.5f;
    public float swaySpeed = 3f;
    public float maxSwayOffset = 2f;

    private Vector3 basePosition;
    private float currentOffset = 0f;
    private float targetOffset = 0f;
    private Vector3 lastTargetPosition;

    void Start()
    {
        basePosition = transform.position;
        if (targetProvider != null && targetProvider.GetTarget() != null)
            lastTargetPosition = targetProvider.GetTarget().position;
    }

    void LateUpdate()
    {
        if (targetProvider == null) return;

        Transform target = targetProvider.GetTarget();
        if (target == null) return;

        // 🧠 Detect horizontal movement direction
        float deltaX = target.position.x - lastTargetPosition.x;
        targetOffset = Mathf.Clamp(deltaX * swayAmount, -maxSwayOffset, maxSwayOffset);

        // 🌀 Smoothly sway camera left/right
        currentOffset = Mathf.Lerp(currentOffset, targetOffset, Time.deltaTime * swaySpeed);
        transform.position = basePosition + new Vector3(currentOffset, 0f, 0f);

        lastTargetPosition = target.position;
    }
}
