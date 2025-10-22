using UnityEngine;
using UnityEngine.Events;

public class GateEffectHandler : MonoBehaviour
{
    public UnityEvent<int> onGateAction;

    public void ApplyGateEffect(int factor)
    {
        onGateAction.Invoke(factor);
    }
}
