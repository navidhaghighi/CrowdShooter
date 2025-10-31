using System;
using System.Collections;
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
    protected GunController.GunType currentGunType;
    public List<GameObject> availableGuns = new();

    public SpriteRenderer muzzleFlashRenderer;

    protected GunDatabase gunDatabase;

    public Transform firePoint;

    public Material defaultMaterial;
    public Material appearMaterial;
    public SpriteRenderer visualRenderer; // or MeshRenderer if 3D
    private MaterialPropertyBlock propertyBlock;

    void OnEnable()
    {
        if (visualRenderer == null || appearMaterial == null || defaultMaterial == null) return;

        propertyBlock ??= new MaterialPropertyBlock();
        visualRenderer.material = appearMaterial;
        StartCoroutine(RunDissolveAppear());
    }

    private IEnumerator RunDissolveAppear()
    {
        float duration = 2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float dissolveAmount = Mathf.Lerp(1f, 0f, elapsed / duration);
            propertyBlock.SetFloat("_DissolveAmount", dissolveAmount);
            visualRenderer.SetPropertyBlock(propertyBlock);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Finalize dissolve
        propertyBlock.SetFloat("_DissolveAmount", 1f);
        visualRenderer.SetPropertyBlock(propertyBlock);

        // Optional: spawn FX burst
        // FXPoolManager.Instance.SpawnAppearBurst(transform.position);

        // Reset material to default
        visualRenderer.material = defaultMaterial;
        visualRenderer.SetPropertyBlock(null);
    }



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
        animatorController.SetGunType(type);
    }

    public virtual void ActivateGun(GunController.GunType type)
    {
        //animatorController.PlayShootAnimation();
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

    public void StopStrafing()
    {
        animatorController.StopStrafing();
    }

    public void StrafeRight()
    {

        animatorController.PlayStrafeRightAnimation();
    }

    public void PlayMuzzleFlash()
    {
        if (muzzleFlashRenderer == null) return;

        muzzleFlashRenderer.enabled = true;
        // Optional: trigger animation via Animator or SpriteAnimator if needed
    }
    public void StrafeLeft() 
    {

        animatorController.PlayStrafeLeftAnimation();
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

    public virtual void Die()
    {
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        healthBar.gameObject.SetActive(false);
        shieldBar.gameObject.SetActive(false);
        animatorController.PlayDeathAnimation();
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
