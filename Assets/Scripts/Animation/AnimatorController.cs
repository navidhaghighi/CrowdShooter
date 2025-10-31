using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    public Animator animator;
    private GunController.GunType gunType;
    //some gun types need specific animations
    public void SetGunType(GunController.GunType type)
    {
        this.gunType = type;
    }

    public void PlayWalkAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Walk");
    }

    public void StopRunAnimation()
    {
        if (animator != null)
            animator.SetBool("Run",false);
    }

    public void PlayIdleAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Idle");
    }

    public void PlayRunAnimation()
    {
        if (animator != null)
            animator.SetBool("Run",true);
    }

    public void StopStrafing()
    {
        if (animator != null)
        {
            animator.SetBool("StrafeLeft", false);
            animator.SetBool("StrafeRight", false);
        }
    }

    public void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
    }

    public void PlayStrafeLeftAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("StrafeRight", false);
            animator.SetBool("StrafeLeft", true);
        }
    }


    public void PlayStrafeRightAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("StrafeLeft", false);
            animator.SetBool("StrafeRight", true);
        }
    }

    public void PlayShootAnimation()
    {
        //i don't have pistol shooting animation, so i use rifle one instead
        if (animator == null)
            return;
        if( gunType == GunController.GunType.Pistol)

            animator.SetBool("ShootRifleSlow",true);
        else animator.SetBool("ShootRifleFast",true);
    }

    public void PlayDeathAnimation()
    {
        if (animator != null)
            animator.SetBool("Die",true); 
    }
}
