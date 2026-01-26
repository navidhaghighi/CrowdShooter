using System.Collections.Generic;
using UnityEngine;

public class GateManager : MonoBehaviour
{
    public static GateManager Instance;

    [Header("Gate Setup")]
    public Transform gateParent;
    public GunDatabase gunDatabase;

    private List<Gate> gates = new List<Gate>();
    private List<GateMover> gateMovers = new List<GateMover>(); // track movers
    private int destroyedGateCount = 0;

    private void Awake()
    {
        Instance = this;
    }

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
        gateMovers.Clear(); // clear movers too
    }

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
            gate.Initialize(info);

            // collect GateMover from same object hierarchy
            var mover = gate.GetComponent<GateMover>();
            if (mover != null)
                gateMovers.Add(mover);
        }
    }

    public int GetDestroyedGateCount() => destroyedGateCount;

    // Set all gate mover speeds
    public void SetGateSpeed(float newSpeed)
    {
        foreach (var mover in gateMovers)
        {
            if (mover != null)
                mover.moveSpeed = newSpeed;
        }
    }

    // ✅ Reset all gate mover speeds back to their defaults
    public void ResetGateSpeed()
    {
        foreach (var mover in gateMovers)
        {
            if (mover != null)
                mover.ResetSpeed(); // call ResetSpeed on GateMover
        }
    }
}