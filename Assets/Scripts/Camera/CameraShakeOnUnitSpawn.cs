using UnityEngine;

public class CameraShakeOnUnitSpawn : MonoBehaviour,IUnitSpawnReaction
{
    public void OnUnitSpawn(CombatUnit spawnedUnit)
    {
        CameraShake.Instance.Shake();
    }

}
