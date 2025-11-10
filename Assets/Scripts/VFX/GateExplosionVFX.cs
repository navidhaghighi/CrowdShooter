using UnityEngine;
using UnityEngine.VFX;

public class GateExplosionVFX : MonoBehaviour, IGateExplosionReaction
{
    private string explosionVfxName = "Explosion";
    private string debrisVfxName = "explosion_debris";


    public void OnGateExplode(Vector3 position, float radius)
    {
        FXManager.Instance.SpawnFX(debrisVfxName,position);
        FXManager.Instance.SpawnFX(explosionVfxName, position);
    }
}
