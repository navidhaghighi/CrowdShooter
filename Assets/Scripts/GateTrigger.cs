using UnityEngine;
using UnityEngine.Events;

public enum GateEffectType { AddSoldiers, MultiplySoldiers, UpgradeGun, ChangeGun }

public class GateTrigger : MonoBehaviour
{
    public GateEffectType effectType;
    public int effectValue;
    public GunController.GunType newGunType;

    public UnityEvent<int> onGateTriggered;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            switch (effectType)
            {
                case GateEffectType.UpgradeGun:
                    onGateTriggered.Invoke(effectValue);
                    break;
                case GateEffectType.ChangeGun:
                    other.GetComponentInParent<GunController>()?.ChangeGun(newGunType);
                    break;
                case GateEffectType.AddSoldiers:
                    onGateTriggered.Invoke(effectValue);
                    break;
                    // Handle other gate types...
            }
        }
    }
}
