using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class CombatUnit : MonoBehaviour
{
    public AnimatorController animatorController;
    public HealthBar healthBar;
    public HealthBar shieldBar;
    public int maxHealth = 100;
    public int maxShield = 100;
    public int maxArmor = 0;

    protected int currentHealth;
    protected int currentShield;
    protected int currentArmor;

    protected bool gunInitialized = false;
    public Transform weaponHolder;
    protected GameObject currentWeapon;
    protected Gun currentGun;
    protected GunController.GunType currentGunType;
    public List<GameObject> availableGuns = new();

    protected GunDatabase gunDatabase;

    public virtual void Initialize(GunController.GunType type, GameObject weaponPrefab, GunDatabase gunDatabase, Action<CombatUnit> onCombatUnitDied)
    {
        currentGunType = type;
        currentHealth = maxHealth;
        currentShield = maxShield;
        currentArmor = maxArmor;

        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);

        shieldBar?.SetMaxHealth(maxShield);
        shieldBar?.SetHealth(currentShield);

        this.gunDatabase = gunDatabase;
        ActivateGun(type);
    }

    public virtual void ActivateGun(GunController.GunType type)
    {
        animatorController.PlayShootAnimation();
        string gunName = type.ToString();
        GameObject matchedGun = availableGuns.Find(g => g.name == gunName);

        if (matchedGun != null)
        {
            matchedGun.SetActive(true);
            currentWeapon = matchedGun;
            currentGun = matchedGun.GetComponent<Gun>();
        }

        var gunData = gunDatabase.GetGun(type);
        currentGun?.Initialize(gunData, currentWeapon.transform);
        gunInitialized = true;
    }

    public virtual void TickGun(float deltaTime)
    {
        if (currentGun != null && gunInitialized)
            currentGun.Tick(deltaTime, transform.position, transform.forward);
    }

    public virtual void TakeDamage(int amount)
    {

        int remaining = amount;

        // 🛡️ Drain shield first
        if (currentShield > 0)
        {
            int absorbed = Mathf.Min(currentShield, remaining);
            currentShield -= absorbed;
            remaining -= absorbed;
            shieldBar?.SetHealth(currentShield);
        }

        // 🦾 Drain armor next
        if (remaining > 0 && currentArmor > 0)
        {
            int absorbed = Mathf.Min(currentArmor, remaining);
            currentArmor -= absorbed;
            remaining -= absorbed;
        }

        // ❤️ Apply remaining damage to health
        if (remaining > 0)
        {
            currentHealth -= remaining;
            healthBar?.SetHealth(currentHealth);

            if (currentHealth <= 0)
                Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
        animatorController.PlayDeathAnimation();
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
