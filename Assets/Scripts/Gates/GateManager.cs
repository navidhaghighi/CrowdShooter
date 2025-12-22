using System.Collections.Generic;
using UnityEngine;

public class GateManager : MonoBehaviour
{
    public static GateManager Instance;

    [Header("Gate Setup")]
    public Transform gateParent;   // Optional: parent for organization
    public GunDatabase gunDatabase;

    private List<Gate> gates = new List<Gate>();
    private int destroyedGateCount = 0;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Disable and unregister all gates.
    /// </summary>
    public void DeleteAllGates()
    {
        foreach (var gate in gates)
        {
            if (gate != null)
            {
                gate.gameObject.SetActive(false);
                gate.DisableGate();
            }
        }
        gates.Clear();
    }

    /// <summary>
    /// Spawns a gate prefab at the given position.
    /// Supports prefabs with one or multiple Gate components.
    /// </summary>
    public void SpawnInlineGate(InlineGateEffect info, Vector3 position, Transform playerPosition)
    {
        GameObject prefabToUse = info.gatePrefab;
        if (prefabToUse == null)
        {
            Debug.LogWarning("GateManager: No gate prefab assigned.");
            return;
        }

        GameObject gateObj = Instantiate(prefabToUse, position, prefabToUse.transform.rotation, gateParent);

        Gate[] gateComponents = gateObj.GetComponentsInChildren<Gate>();
        if (gateComponents == null || gateComponents.Length == 0)
        {
            Debug.LogWarning("GateManager: Spawned object does not contain any Gate components.");
            return;
        }

        foreach (var gate in gateComponents)
        {
            gates.Add(gate);

            // Initialize with inline data instead of ScriptableObject
            gate.Initialize(info);
        }
    }

    public int GetDestroyedGateCount()
    {
        return destroyedGateCount;
    }

    public void OnLevelWon(LevelData level)
    {
        DeleteAllGates();
    }

    public void OnLevelFailed(LevelData level)
    {
        DeleteAllGates();
    }
}
