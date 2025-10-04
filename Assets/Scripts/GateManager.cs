using UnityEngine;
using UnityEngine.Events;

public class GateManager : MonoBehaviour
{
    [Header("Gate Setup")]
    public Transform gateParent; // Optional: parent for organization
    public GameObject defaultGatePrefab; // Fallback if SpawnInfo.prefab is null

    public GunDatabase gunDatabase;
    /// <summary>
    /// Spawns a gate at the given position using SpawnInfo data.
    /// </summary>
    /// <param name="info">SpawnInfo containing gate type, value, etc.</param>
    /// <param name="position">World position to spawn the gate.</param>
    /// <param name="onActivated">Callback for gate activation event.</param>
    public void SpawnGate(GateSpawnInfo info, Vector3 position,Transform playerPosition, UnityAction<GateSpawnInfo, int> onActivated)
    {
        GameObject prefabToUse = info.prefab != null ? info.prefab : defaultGatePrefab;
        if (prefabToUse == null)
        {
            Debug.LogWarning("GateManager: No gate prefab assigned.");
            return;
        }

        GameObject gateObj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation, gateParent);
        var mover = gateObj.AddComponent<ApproachPlayer>();
        mover.SetTarget(playerPosition);
        mover.isEnemy = false;// Optional: add behavior if needed
        Gate gate = gateObj.GetComponent<Gate>();
        if (gate == null)
        {
            Debug.LogWarning("GateManager: Spawned object does not contain a Gate component.");
            return;
        }

        gate.Initialize(info,gunDatabase); // Inject SpawnInfo into gate
        gate.onGateActivated.AddListener(onActivated); // Relay activation event
    }
}
