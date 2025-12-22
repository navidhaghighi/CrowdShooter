using UnityEngine;

public class DisableOnCounterZero : MonoBehaviour, IGateValueReaction
{
    [SerializeField]
    private Gate gate;
    public void OnGateValueChanged(int value)
    {
        if(value <= 0)
            gate.DisableGate(); 
    }
}
