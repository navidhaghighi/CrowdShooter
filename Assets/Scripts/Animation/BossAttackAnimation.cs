using UnityEngine;

public class BossAttackAnimation : MonoBehaviour, IAttackInitiatedReaction
{
    [SerializeField]
    private Animator animator;
    public void OnAttack()
    {
        animator.SetTrigger("Stomp");
    }
}
