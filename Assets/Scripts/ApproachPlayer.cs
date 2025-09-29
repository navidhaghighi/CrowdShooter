using UnityEngine;

public class ApproachPlayer : MonoBehaviour
{
    private Vector3 targetPosition;
    public float moveSpeed = 3f;
    public bool faceTarget = false;
    private bool hasTarget = false;

    void Update()
    {
        if (!hasTarget) return;

        Vector3 direction = (targetPosition - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        if (faceTarget)
        {
            Vector3 lookDirection = targetPosition - transform.position;
            if (lookDirection != Vector3.zero)
                transform.forward = lookDirection.normalized;
        }
    }

    public void SetTarget(Transform t)
    {
        targetPosition = t.position; // Lock initial position
        hasTarget = true;
    }
}
