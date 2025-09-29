using UnityEngine;
using UnityEngine.Events;

public class GateEffectHandler : MonoBehaviour
{
    public SoldierManager soldierManager;
    public UnityEvent<int> onGateAction;

    public void ApplyGateEffect(int factor)
    {
        onGateAction.Invoke(factor);
    }
}
