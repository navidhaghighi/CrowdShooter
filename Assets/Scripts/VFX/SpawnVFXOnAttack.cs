using UnityEngine;
using UnityEngine.VFX;

public class SpawnVFXOnAttack : MonoBehaviour,IAttackHappenedReaction
{


    public void OnAttackHappened()
    {
        FXManager.Instance.SpawnFX("boss_shock", transform.position);
    }
}
