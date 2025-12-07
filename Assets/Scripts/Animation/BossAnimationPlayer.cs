using System;
using UnityEngine;

public class BossAnimationPlayer : MonoBehaviour,IBossEvents
{
    [SerializeField]
    private Animator animator;

    [SerializeField] private MonoBehaviour[] attackHappenedReactionSources;
    private IAttackHappenedReaction[] attackHappenedReactions;

    private void Start()
    {
        attackHappenedReactions = Array.ConvertAll(attackHappenedReactionSources, x => x as IAttackHappenedReaction);

    }
    public void StartedWalking()
    {
        animator.SetBool("Walk", true);
    }

    public void StompLanded()
    {
        foreach (var reaction in attackHappenedReactions)
        {
            reaction.OnAttackHappened();
        }
    }

    public void StoppedWalking()
    {
        animator.SetBool("Walk", false);
    }

    public void Died()
    {
        animator.SetTrigger("Die");
    }
}
