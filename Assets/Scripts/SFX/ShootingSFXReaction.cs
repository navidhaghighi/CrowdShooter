using UnityEngine;
using System.Collections;

public class ShootingSfxReaction : MonoBehaviour, ISoldierCountChangedReaction,IGunShotTarget
{
    [Header("Single gunshot SFX key")]
    [SerializeField] private string gunshotSfx = "shoot";   // one audio clip only

    private int soldierCount;


    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        soldierCount = newCount;
    }


    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        SoundManager.Instance.PlaySound(gunshotSfx,transform.position,0.15f);
    }
}