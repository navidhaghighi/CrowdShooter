using UnityEngine;
using UnityEngine.Events;

public class GateMover : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public bool stopAfterHero = false;

    [Header("Behavior")]
    public bool faceTarget = false;

    private float defaultSpeed;
    public UnityEvent onStartMoving;
    public UnityEvent onReachedTarget;

    private Transform target;
    private bool hasStartedMoving = false;
    private bool hasReachedStopZone = false;

    private const float stopDistance = 2.5f;

    void Awake()
    {
        defaultSpeed = moveSpeed;
        onStartMoving ??= new UnityEvent();
        onReachedTarget ??= new UnityEvent();
    }

    public void ResetSpeed()
    {
        moveSpeed = defaultSpeed;
    }


    void Start()
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        var units = herd != null ? herd.GetAllSoldiers() : null;
        if (units != null && units.Count > 0)
            target = units[0].transform;

    }


    public void StopWhenReachingHero()
    {
        stopAfterHero = true;
    }

    void Update()
    {
        if (stopAfterHero && hasReachedStopZone) return;

        // Move root along Z only; preserve current Y and X
        Vector3 pos = transform.position;
        pos.z -= moveSpeed * Time.deltaTime;
        transform.position = pos;

        if (!hasStartedMoving)
        {
            hasStartedMoving = true;
            onStartMoving?.Invoke();
        }

        if (!hasReachedStopZone && target != null)
        {
            float zDistance = transform.position.z - target.position.z;
            if (zDistance <= stopDistance)
            {
                hasReachedStopZone = true;
                onReachedTarget?.Invoke();
            }
        }

        if (faceTarget && target != null)
        {
            // Only rotate around Y; keep X/Z upright, do not affect pitch/roll
            Vector3 lookDir = target.position - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(lookDir, Vector3.up);
        }
    }
}
