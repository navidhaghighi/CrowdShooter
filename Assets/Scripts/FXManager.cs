using UnityEngine;

public class FXManager : MonoBehaviour
{
    public ParticleSystem spawnEffect;

    public Vector3 spawnEffectRotationEuler;
    public Vector3 spawnEffectOffset;


    private void Start()
    {
        CombatUnitManager.Instance.RegisterSoldierSpawnedAction(OnSoldierSpawned);
    }

    private void OnSoldierSpawned(CombatUnit unit)
    {
        // Example: Play a spawn effect at the unit's position
        Debug.Log($"FXManager: Soldier spawned at {unit.transform.position}");
        Quaternion spawnRotation = Quaternion.Euler(spawnEffectRotationEuler);
        Instantiate(spawnEffect, unit.transform.position+spawnEffectOffset, spawnRotation, unit.transform);

    }
}
