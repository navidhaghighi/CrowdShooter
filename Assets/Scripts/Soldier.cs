using System;
using UnityEngine;

public class Soldier : CombatUnit
{
    public event Action<Soldier> OnSoldierDied;
    public bool isStartingSoldier = false;

    public override void Initialize(GunController.GunType type, GameObject weaponPrefab, GunDatabase gunDatabase,Action<CombatUnit> onsoldierdied)
    {
        this.OnSoldierDied = onsoldierdied;
        base.Initialize(type, weaponPrefab, gunDatabase,onsoldierdied);
    }

    protected override void Die()
    {
        OnSoldierDied?.Invoke(this);
        base.Die();
    }
}
