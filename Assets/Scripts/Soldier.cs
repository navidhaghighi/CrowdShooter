using NUnit.Framework.Constraints;
using System;
using UnityEngine;

public class Soldier : CombatUnit
{

    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    public event Action<CombatUnit> OnSoldierDied;
    public bool isStartingSoldier = false;

    [Header("Visuals")]
    [SerializeField] private Renderer[] renderers; // ✅ assign soldier mesh + all guns here

    protected override void Start()
    {
        base.Start();
        gunChangeReactions = Array.ConvertAll(gunChangeReactionSources, x => x as IGunChangeReaction);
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
    }

    public void OnGunChange(GunController.GunType newGunType)
    {

        foreach (var reaction in gunChangeReactions)
        {
            reaction?.OnGunChange(newGunType);
        }
        // Update visuals, stats, or icon
        Debug.Log($"{name} notified: gun changed to {newGunType}");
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

    public override void Die()
    {
        OnSoldierDied?.Invoke(this);
        base.Die();
    }

    public bool IsVisible()
    {
        foreach (var r in renderers)
        {
            if (r != null && r.enabled) return true;
        }
        return false;
    }

}
