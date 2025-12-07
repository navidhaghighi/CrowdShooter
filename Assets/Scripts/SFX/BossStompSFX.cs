using UnityEngine;

public class BossStompSFX : MonoBehaviour,IAttackHappenedReaction
{
    public void OnAttackHappened()
    {
        SoundManager.Instance.PlaySound("BossStomp",transform.position);
    }


}
