using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FXManager : MonoBehaviour
{
    public static FXManager Instance { get; private set; }

    [System.Serializable]
    public class FXEntry
    {
        public string name;
        public GameObject prefab;
        public Vector3 offset;
    }

    [Header("Registered FX Prefabs")]
    [SerializeField] private FXEntry[] fxEntries;

    private Dictionary<string, GameObject> fxLookup;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        fxLookup = new Dictionary<string, GameObject>();

        foreach (var entry in fxEntries)
        {
            if (!fxLookup.ContainsKey(entry.name))
                fxLookup.Add(entry.name, entry.prefab);
        }
    }

    public void SpawnFX(string fxName, Vector3 position, Transform parent = null, Quaternion rotation = default)
    {
        if (!fxLookup.ContainsKey(fxName))
        {
            Debug.LogWarning($"FXManager: No FX registered with name '{fxName}'");
            return;
        }

        GameObject prefab = fxLookup[fxName];
        Vector3 offset = fxEntries.FirstOrDefault(x => x.name == fxName).offset;
        Quaternion finalRotation = rotation == default ? Quaternion.identity : rotation;

        GameObject instance = Instantiate(prefab, position + offset, finalRotation);

        if (parent != null)
        {
            instance.transform.SetParent(parent, worldPositionStays: true);
        }
    }

}
