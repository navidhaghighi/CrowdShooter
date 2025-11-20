using UnityEngine;
using UnityEngine.Events;

public class GateManager : MonoBehaviour
{
    public static GateManager Instance;
    [Header("Gate Setup")]
    public Transform gateParent; // Optional: parent for organization
    public GunDatabase gunDatabase;
    public CombatUnitManager unitManager;
    public UnityEvent<GateActivationPayload> onGatedestroyed;
    [SerializeField]
    [Header("Gate Activation Routing")]
    private UnityEvent<GateActivationPayload> onGateActivated;


    private void Awake()
    {
        Instance = this;
    }
    /// <summary>
    /// Spawns a gate at the given position using SpawnInfo data.
    /// </summary>
    /// <param name="info">SpawnInfo containing gate type, value, etc.</param>
    /// <param name="position">World position to spawn the gate.</param>
    /// <param name="onActivated">Callback for gate activation event.</param>
    public void SpawnGate(GateEffectInfo info, Vector3 position, Transform playerPosition)
    {
        GameObject prefabToUse = info.gatePrefab;
        if (prefabToUse == null)
        {
            Debug.LogWarning("GateManager: No gate prefab assigned.");
            return;
        }

        GameObject gateObj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation, gateParent);



        Gate gate = gateObj.GetComponentInChildren<Gate>();
        var mover = gateObj.AddComponent<GateMover>();
        mover.Initialize( gate);
        if (gate == null)
        {
            Debug.LogWarning("GateManager: Spawned object does not contain a Gate component.");
            return;
        }

        gate.Initialize(info, gunDatabase,mover); // Inject SpawnInfo into gate

        // ✅ Register gate as a target
        TargetingSystem2D.RegisterTarget(gate);
    }

    public void OnGateActivated(GateActivationPayload gatePayload)
    {
        onGateActivated?.Invoke(gatePayload);
    }
}
