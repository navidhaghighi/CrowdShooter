using UnityEngine;
using UnityEngine.Events;

public class GateTrigger : MonoBehaviour
{
    public UnityEvent<Collider> onGateEntered;

    void OnTriggerEnter(Collider other)
    {
        onGateEntered?.Invoke(other);
    }
}
