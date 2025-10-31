using UnityEngine;

public class GateMover : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("Behavior")]
    public bool faceTarget = false;

    public Transform target;

    void Update()
    {
        // Always move forward along Z axis
        float step = moveSpeed * Time.deltaTime;
        transform.position -= new Vector3(0f, 0f, step);

        // Optional: face target if assigned
        if (faceTarget && target != null)
        {
            Vector3 lookDir = target.position - transform.position;
            lookDir.y = 0f;
            lookDir.x = 0f; // Lock rotation to Z-axis only
            if (lookDir != Vector3.zero)
                transform.forward = lookDir.normalized;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
