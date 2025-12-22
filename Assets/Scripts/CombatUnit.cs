using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ilumisoft.HealthSystem;
using Ilumisoft.HealthSystem.UI;
public abstract class CombatUnit : MonoBehaviour,IDamageable
{
    [SerializeField] private MonoBehaviour[] hitReactionSources;
    [SerializeField] private MonoBehaviour[] deathReactionSources;
    [Header("Defense Upgrade")]
    public float defenseMultiplier = 1f; // 1.0 = normal damage, <1.0 = reduced damage
    public int defenseLevel = 0;         // optional: track upgrade level
    public int CurrentHealth => currentHealth;

    private IHitReaction[] hitReactions;
    private IDeathReaction[] deathReactions;

    private float cachedWidth = 1f;
    public float Width => cachedWidth;
    public bool Dead => currentHealth <= 0;
    public HealthComponent healthBar;
    public HealthComponent shieldBar;
    public int maxHealth = 100;
    public int maxShield = 100;
    public int maxArmor = 0;

    private int currentHealth;
    protected int currentShield;
    protected int currentArmor;

    protected bool gunInitialized = false;
    public Transform weaponHolder;
    protected GameObject currentWeapon;
    protected GunController.GunType currentGunType;
    public List<GameObject> availableGuns = new();

    protected GunDatabase gunDatabase;

    public Transform firePoint;


    [Header("Damage Response")]
    public int hitReactionThreshold = 10; // ✅ NEW: damage threshold to trigger hit animation

    protected virtual void OnEnable()
    {

    }


    protected virtual void Start()
    {
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IHitReaction);
        deathReactions = Array.ConvertAll(deathReactionSources, x => x as IDeathReaction);
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
            cachedWidth = renderer.bounds.size.x;
    }



    public virtual void Initialize(
        GunController.GunType type,
        GameObject weaponPrefab,
        GunDatabase gunDatabase,
        Action<CombatUnit> onCombatUnitDied)
    {
        currentGunType = type;
        currentHealth = maxHealth;
        currentShield = maxShield;
        currentArmor = maxArmor;

        healthBar?.SetHealth(currentHealth);

        this.gunDatabase = gunDatabase;

        // ✅ NEW: ask SoldierBank for defense level
        if (SoldierBank.Instance != null)
        {
            defenseLevel = SoldierBank.Instance.SoldierDefense;

            // Example formula: each level reduces damage by 10%
            defenseMultiplier = 1f - (0.1f * defenseLevel);

            // Clamp so you never reduce below 20% of incoming damage
            defenseMultiplier = Mathf.Clamp(defenseMultiplier, 0.2f, 1f);
        }
    }

    public void DeactivateGun()
    {
        foreach (var gun in availableGuns)
            gun.SetActive(false);
    }

    public virtual void ActivateGun(GunController.GunType type)
    {
        string gunName = type.ToString();
        GameObject matchedGun = availableGuns.Find(g => g.name == gunName);

        if (matchedGun != null)
        {
            matchedGun.SetActive(true);
            currentWeapon = matchedGun;
        }

        var gunData = gunDatabase.GetGun(type);
        gunInitialized = true;
    }

    public virtual void TakeDamage(int amount)
    {
        // Apply defense multiplier
        int adjustedDamage = Mathf.RoundToInt(amount * defenseMultiplier);

        int remaining = adjustedDamage;

        foreach (var hitReaction in hitReactions)
        {
            hitReaction.OnHit(adjustedDamage, gameObject);
        }

        // Shield absorbs first
        if (currentShield > 0)
        {
            int absorbed = Mathf.Min(currentShield, remaining);
            currentShield -= absorbed;
            remaining -= absorbed;
            shieldBar?.SetHealth(currentShield);
        }

        // Armor absorbs next
        if (remaining > 0 && currentArmor > 0)
        {
            int absorbed = Mathf.Min(currentArmor, remaining);
            currentArmor -= absorbed;
            remaining -= absorbed;
        }

        // Health takes the rest
        if (remaining > 0)
        {
            currentHealth -= remaining;
            healthBar?.SetHealth(currentHealth);

            if (currentHealth <= 0)
                Die();
        }
    }
    public virtual void Die()
    {
        foreach (var deathReaction in deathReactions)
            deathReaction.OnDeath();
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        healthBar.gameObject.SetActive(false);
        shieldBar?.gameObject.SetActive(false);
        yield return new WaitForSeconds(3f);
        gameObject.SetActive(false);
    }

    public GunController.GunType GetGunType() => currentGunType;

    public void SetGunType(GunController.GunType type)
    {
        gunInitialized = false;
        currentGunType = type;
        foreach (var gun in availableGuns)
            gun.SetActive(false);
        ActivateGun(type);
    }
}
