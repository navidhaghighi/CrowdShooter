using System;
using UnityEngine;

public class Soldier : CombatUnit
{
    public event Action<Soldier> OnSoldierDied;
    public bool isStartingSoldier = false;

    [Header("Visuals")]
    [SerializeField] private Renderer meshRenderer; // ✅ Assign in inspector or via prefab setup

    public override void Initialize(GunController.GunType type, GameObject weaponPrefab, GunDatabase gunDatabase, Action<CombatUnit> onsoldierdied)
    {
        this.OnSoldierDied = onsoldierdied;
        base.Initialize(type, weaponPrefab, gunDatabase, onsoldierdied);
    }

    public override void Die()
    {
        OnSoldierDied?.Invoke(this);
        base.Die();
    }

    public bool IsVisible()
    {
        return meshRenderer != null && meshRenderer.enabled;
    }


    public void ShowVisual()
    {
        if (meshRenderer != null)
            meshRenderer.enabled = true;
    }


    public void HideVisual()
    {
        if (meshRenderer != null)
            meshRenderer.enabled = false;

        // ✅ Optionally disable other visuals like trails, animations, etc.
    }
}
