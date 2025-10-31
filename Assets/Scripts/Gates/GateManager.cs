using UnityEngine;
using UnityEngine.Events;

public class GateManager : MonoBehaviour
{
    [Header("Gate Setup")]
    public Transform gateParent; // Optional: parent for organization
    public GunDatabase gunDatabase;
    public CombatUnitManager unitManager;

    /// <summary>
    /// Spawns a gate at the given position using SpawnInfo data.
    /// </summary>
    /// <param name="info">SpawnInfo containing gate type, value, etc.</param>
    /// <param name="position">World position to spawn the gate.</param>
    /// <param name="onActivated">Callback for gate activation event.</param>
    public void SpawnGate(GateEffectInfo info, Vector3 position, Transform playerPosition, UnityAction<GateActivationPayload> onActivated)
    {
        GameObject prefabToUse = info.gatePrefab;
        if (prefabToUse == null)
        {
            Debug.LogWarning("GateManager: No gate prefab assigned.");
            return;
        }

        GameObject gateObj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation, gateParent);
        var mover = gateObj.AddComponent<GateMover>();
        mover.SetTarget(playerPosition);

        Gate gate = gateObj.GetComponentInChildren<Gate>();
        if (gate == null)
        {
            Debug.LogWarning("GateManager: Spawned object does not contain a Gate component.");
            return;
        }

        gate.Initialize(info, gunDatabase); // Inject SpawnInfo into gate
        gate.onGateActivated.AddListener(onActivated); // Relay activation event

        // ✅ Register gate as a target
        TargetingSystem2D.RegisterTarget(gate);
    }
}
