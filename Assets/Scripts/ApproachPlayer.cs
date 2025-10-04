using UnityEngine;

public class ApproachPlayer : MonoBehaviour
{
    private Transform targetTransform;
    private Vector3 targetPosition;
    public float moveSpeed = 3f;
    public bool faceTarget = false;
    private bool hasTarget = false;
    public float reachThreshold=0.2f;
    public float rotateThreshold = 1.5f;

    public bool isEnemy;
    void Update()
    {
        if (!hasTarget || targetTransform == null) return;

        float distance = Vector3.Distance(transform.position, targetTransform.position);

        // Rotate toward target if close
        if (faceTarget && distance <= rotateThreshold && isEnemy)
        {
            Vector3 lookDirection = (targetTransform.position - transform.position);
            lookDirection.y = 0f;
            if (lookDirection != Vector3.zero)
                transform.forward = lookDirection.normalized;
        }


        // Move only along Z
        float directionZ = Mathf.Sign(targetPosition.z - transform.position.z);
        float distanceZ = Mathf.Abs(targetPosition.z - transform.position.z);

        if (distanceZ <= reachThreshold && !isEnemy)
        {
            gameObject.SetActive(false);

        }

        float step = moveSpeed * Time.deltaTime;
        float moveZ = Mathf.Min(step, distanceZ) * directionZ;

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            transform.position.z + moveZ
        );
    }

    public void SetTarget(Transform t)
    {
        targetTransform = t;
        targetPosition = t.position;
        hasTarget = true;
    }

    public void SetTargetPosition(Vector3 pos)
    {
        targetTransform = null;
        targetPosition = pos;
        hasTarget = true;
    }
}
