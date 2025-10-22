using UnityEngine;

public class GateMover : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float reachThreshold = 0.01f;
    public Transform target;

    [Header("Behavior")]
    public bool disableOnArrival = true;
    public bool faceTarget = false;

    private bool hasTarget = false;

    void Start()
    {
        if (target != null)
            hasTarget = true;
    }

    void Update()
    {
        if (!hasTarget || target == null) return;

        float zDistance = Mathf.Abs(transform.position.z - target.position.z);

        if (zDistance <= reachThreshold)
        {
            if (disableOnArrival)
                gameObject.SetActive(false);

            hasTarget = false;
            return;
        }

        float directionZ = Mathf.Sign(target.position.z - transform.position.z);
        float step = moveSpeed * Time.deltaTime;
        float moveZ = Mathf.Min(step, zDistance) * directionZ;

        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            transform.position.z + moveZ
        );

        if (faceTarget)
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
        hasTarget = true;
    }
}
