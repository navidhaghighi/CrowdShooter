using UnityEngine;

public class AnimationReactionOnEffect : MonoBehaviour,IStatusEffectReaction
{
    [SerializeField]
    private Animator animator;
    public void OnEffectApplied(GunEffectType effect, GameObject enemy)
    {
        var animator = enemy.GetComponent<Animator>();
        if (animator == null) return;
        switch (effect)
        {
            case GunEffectType.Slow:
                animator.speed = 0.5f;
                break;
            case GunEffectType.Stun:
                animator.speed = 0f;
                break;
            default:
                break;
        }
    }

    public void OnEffectRemoved(GunEffectType effect, GameObject enemy)
    {
        animator.speed = 1f;
    }


}
