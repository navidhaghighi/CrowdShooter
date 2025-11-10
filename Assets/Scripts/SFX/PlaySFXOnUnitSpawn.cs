using UnityEngine;

public class PlaySFXOnUnitSpawn : MonoBehaviour,IUnitSpawnReaction
{



    public void OnUnitSpawn(CombatUnit spawnedUnit)
    {
        SoundManager.Instance.PlaySound("unit_spawn", spawnedUnit.transform.position);
        SoundManager.Instance.PlaySound("pistol_shot", spawnedUnit.transform.position);
    }
}
