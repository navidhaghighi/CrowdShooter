using UnityEngine;

public class EnemyHitSFX : MonoBehaviour,IHitReaction
{
    public void OnHit(int amount, GameObject hitObject)
    {
        SoundManager.Instance.PlaySound("enemy_hit", hitObject.transform.position);
    }


}
