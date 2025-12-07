using UnityEngine;

public class SoldierAnimation : MonoBehaviour, ISoldierEvents
{
    [SerializeField] private Animator animator;

    public void OnSoldierInitialized(Soldier soldier)
    {
        // Could set Idle here, but better to let SetState handle it
    }

    public void OnSoldierStateChanged(Soldier soldier, SoldierState newState)
    {
        animator.SetBool("Idle", newState.HasFlag(SoldierState.Idle));
        animator.SetBool("Run", newState.HasFlag(SoldierState.Running));
        animator.SetBool("Shoot", newState.HasFlag(SoldierState.Shooting));
        animator.SetBool("Celebrate", newState.HasFlag(SoldierState.Celebrating));
    }

}