using UnityEngine;

public class DeactivationLogger : MonoBehaviour
{
    private void OnDisable()
    {
        Debug.LogWarning($"{name} was deactivated at {Time.time}", this);
    }

    private void OnDestroy()
    {
        Debug.LogWarning($"{name} was destroyed at {Time.time}", this);
    }
}