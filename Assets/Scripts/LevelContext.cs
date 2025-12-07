using System.Collections.Generic;
using UnityEngine;

public class LevelContext : MonoBehaviour
{
    public static LevelContext Instance { get; private set; }

    // Central dictionary for all registered objects
    private Dictionary<string, Object> objectsById = new Dictionary<string, Object>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // optional if you want persistence across scenes
    }

    /// <summary>
    /// Register any UnityEngine.Object (GameObject, Transform, CanvasGroup, AudioSource, etc.)
    /// </summary>
    public void RegisterObject(string id, Object obj)
    {
        if (string.IsNullOrEmpty(id) || obj == null)
        {
            Debug.LogWarning("LevelContext: Tried to register null object or empty id.");
            return;
        }

        objectsById[id] = obj;
    }

    /// <summary>
    /// Get a single object by id, cast to type T.
    /// </summary>
    public T GetObject<T>(string id) where T : Object
    {
        if (objectsById.TryGetValue(id, out var obj))
        {
            return obj as T;
        }

        Debug.LogWarning($"LevelContext: No object registered for id '{id}'");
        return null;
    }

    /// <summary>
    /// Check if an object exists for the given id.
    /// </summary>
    public bool HasObject(string id) => objectsById.ContainsKey(id);

    /// <summary>
    /// Remove an object from the registry.
    /// </summary>
    public void UnregisterObject(string id)
    {
        if (objectsById.ContainsKey(id))
            objectsById.Remove(id);
    }
}
