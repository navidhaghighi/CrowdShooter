using DG.Tweening;
using NUnit.Framework.Constraints;
using System;
using UnityEngine;

public class Soldier : CombatUnit
{
    [SerializeField] private MonoBehaviour[] gunShotReactionSources;
    private IGunShotTarget[] gunShotReactions;
    public SoldierState CurrentState { get; private set; } = SoldierState.Idle;
    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    [SerializeField] private MonoBehaviour[] soldierEventSources;
    private ISoldierEvents[] soldierSources;



    public event Action<CombatUnit> OnSoldierDied;

    [Header("Visuals")]
    [SerializeField] private Renderer[] renderers; // ✅ assign soldier mesh + all guns here
    public float LastStrafeDirection { get; private set; }

    protected void Awake()
    {

        gunShotReactions = Array.ConvertAll(gunShotReactionSources, x => x as IGunShotTarget);
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);
        soldierSources = Array.ConvertAll(soldierEventSources, x => x as ISoldierEvents);
    }

    public override void Initialize(GunController.GunType type, GameObject weaponPrefab, GunDatabase gunDatabase, Action<CombatUnit> onsoldierdied)
    {
        this.OnSoldierDied = onsoldierdied;
        base.Initialize(type, weaponPrefab, gunDatabase, onsoldierdied);

        // ✅ If weaponPrefab is spawned dynamically, add its renderer to the array
        if (weaponPrefab != null)
        {
            var gunRenderer = weaponPrefab.GetComponentInChildren<Renderer>();
            if (gunRenderer != null)
            {
                // Expand array dynamically
                var newArray = new Renderer[renderers.Length + 1];
                renderers.CopyTo(newArray, 0);
                newArray[renderers.Length] = gunRenderer;
                renderers = newArray;
            }
        }

        foreach (var item in soldierSources)
        {
            item.OnSoldierInitialized(this);
        }
    }

    public override void TakeDamage(int amount)
    {
        // If shield power-up is active, ignore damage completely
        // (SoldierState.Shielded is set by ShieldController when active)
        if (CurrentState.HasFlag(SoldierState.Shielded))
        {
            // Optionally: play a "shield hit" reaction here
            return;
        }
        base.TakeDamage(amount);
    }

    public void Shoot(Vector3 position , Vector3 direction, float distance)
    {
        foreach (var item in gunShotReactions)
        {
            item.OnGunShotTarget(null,20,position,direction,distance);
        }
    }


    public void StartStrafe(float direction)
    {
        // ✅ Prevent strafing while running
        if (CurrentState.HasFlag(SoldierState.Running))
            return;

        LastStrafeDirection = direction;
        AddState(SoldierState.Strafing);

        foreach (var item in soldierSources)
            item.OnSoldierStateChanged(this, SoldierState.Strafing);
    }

    public void StopStrafe()
    {
        RemoveState(SoldierState.Strafing);

        foreach (var item in soldierSources)
        {
            item.OnSoldierStateChanged(this, CurrentState);
        }
    }

    public void AddState(SoldierState state)
    {
        CurrentState |= state;
        foreach (var item in soldierSources)
            item.OnSoldierStateChanged(this, CurrentState);
    }

    public void RemoveState(SoldierState state)
    {
        CurrentState &= ~state;
        foreach (var item in soldierSources)
            item.OnSoldierStateChanged(this, CurrentState);
    }


    public void StartRun()
    {
        foreach (var item in soldierSources)
        {
            item.OnSoldierStateChanged(this, SoldierState.Running);
        }
    }

    public void StopRun()
    {
        foreach (var item in soldierSources)
        {
            item.OnSoldierStateChanged(this, SoldierState.Shooting);
        }
        ActivateGun(currentGunType);

    }

    public void OnGunChange(GunController.GunType newGunType)
    {

        foreach (var reaction in gunChangeReactions)
        {
            reaction?.OnGunChange(newGunType,5);
        }
        // Update visuals, stats, or icon
        SetGunType(newGunType);
    }

    protected override  void OnEnable()
    {
        // Subscribe to GunController event
        if (GunController.Instance != null)
            GunController.Instance.onGunChanged += OnGunChange;
    }

    void OnDisable()
    {
        // Unsubscribe to avoid leaks
        if (GunController.Instance != null)
            GunController.Instance.onGunChanged -= OnGunChange;
    }

    public void OnGameWon()
    {
        DeactivateGun();
        foreach (var item in soldierSources)
        {
            item.OnSoldierStateChanged(this, SoldierState.Celebrating);
        }
    }



    public override void Die()
    {
        OnSoldierDied?.Invoke(this);
        base.Die();
    }

    public bool IsVisible()
    {
        if(isActiveAndEnabled== false) return false;
        foreach (var r in renderers)
        {
            if (r != null && r.enabled) return true;
        }
        return false;
    }

}

[System.Flags]
public enum SoldierState
{
    None = 0,
    Idle = 1 << 0,
    Running = 1 << 1,
    Shooting = 1 << 2,
    Celebrating = 1 << 3,
    Dead = 1 << 4,
    Shielded = 1 << 5,
    Strafing = 1 << 6 
}