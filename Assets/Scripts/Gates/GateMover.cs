using UnityEngine;
using UnityEngine.Events;

public class GateMover : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public bool stopAfterHero = false;

    [Header("Behavior")]
    public bool faceTarget = false;

    public UnityEvent onStartMoving;
    public UnityEvent onReachedTarget;

    private Transform target;
    private Gate gate;
    private bool hasStartedMoving = false;
    private bool hasReachedStopZone = false;

    private const float stopDistance = 2.5f; // ✅ Stop 2.5 meters before hero

    void Awake()
    {
        if (onStartMoving == null)
            onStartMoving = new UnityEvent();

        if (onReachedTarget == null)
            onReachedTarget = new UnityEvent();
    }

    void Start()
    {
        var units = CombatUnitManager.Instance.GetAllUnits();
        if (units.Count > 0)
            target = units[0].transform;

        gate = GetComponentInChildren<Gate>();
    }

    public void Initialize(Gate gateComponent)
    {
        gate = gateComponent;
    }

    public void StopWhenReachingHero()
    {
        stopAfterHero = true;
    }

    void Update()
    {
        if (stopAfterHero && hasReachedStopZone) return;

        float step = moveSpeed * Time.deltaTime;
        transform.position -= new Vector3(0f, 0f, step);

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
                gate.isPassedHero = true;
                gate.heroZThreshold = target.position.z;
                onReachedTarget?.Invoke();
            }
        }

        if (faceTarget && target != null)
        {
            Vector3 lookDir = target.position - transform.position;
            lookDir.y = 0f;
            lookDir.x = 0f;
            if (lookDir != Vector3.zero)
                transform.forward = lookDir.normalized;
        }
    }
}
