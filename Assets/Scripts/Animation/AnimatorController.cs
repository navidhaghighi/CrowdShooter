using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayWalkAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Walk");
    }

    public void PlayShootAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Shoot");
    }

    public void PlayDeathAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Die"); // Or use animator.SetBool("IsDead", true);
    }
}
