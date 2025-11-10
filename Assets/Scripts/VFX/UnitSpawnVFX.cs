using UnityEngine;

public class UnitSpawnVFX : MonoBehaviour,IUnitSpawnReaction
{
    public void OnUnitSpawn(CombatUnit spawnedObject)
    {
        FXManager.Instance.SpawnFX("unit_spawn", spawnedObject.transform.position,spawnedObject.transform, Quaternion.identity);
    }  
}
