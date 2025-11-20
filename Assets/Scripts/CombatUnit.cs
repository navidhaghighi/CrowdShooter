using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CombatUnit : MonoBehaviour,IDamageable
{
    [SerializeField] private MonoBehaviour[] hitReactionSources;
    [SerializeField] private MonoBehaviour[] deathReactionSources;

    public int CurrentHealth => currentHealth;

    private IHitReaction[] hitReactions;
    private IDeathReaction[] deathReactions;

    private float cachedWidth = 1f;
    public float Width => cachedWidth;
    public bool Dead => currentHealth <= 0;
    public AnimatorController animatorController;
    public HealthBar healthBar;
    public HealthBar shieldBar;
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

    public SpriteRenderer muzzleFlashRenderer;
    protected GunDatabase gunDatabase;

    public Transform firePoint;

    public Material defaultMaterial;
    public Material appearMaterial;
    public SpriteRenderer visualRenderer;
    private MaterialPropertyBlock propertyBlock;

    [Header("Damage Response")]
    public int hitReactionThreshold = 10; // ✅ NEW: damage threshold to trigger hit animation

    protected virtual void OnEnable()
    {
        if (visualRenderer == null || appearMaterial == null || defaultMaterial == null) return;

        propertyBlock ??= new MaterialPropertyBlock();
        visualRenderer.material = appearMaterial;
        StartCoroutine(RunDissolveAppear());
    }


    protected virtual void Start()
    {
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IHitReaction);
        deathReactions = Array.ConvertAll(deathReactionSources, x => x as IDeathReaction);
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
            cachedWidth = renderer.bounds.size.x;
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

        propertyBlock.SetFloat("_DissolveAmount", 1f);
        visualRenderer.SetPropertyBlock(propertyBlock);
        visualRenderer.material = defaultMaterial;
        visualRenderer.SetPropertyBlock(null);
    }

    public virtual void Initialize(GunController.GunType type, GameObject weaponPrefab, GunDatabase gunDatabase, Action<CombatUnit> onCombatUnitDied)
    {
        currentGunType = type;
        currentHealth = maxHealth;
        currentShield = maxShield;
        currentArmor = maxArmor;

        healthBar?.SetHealth(currentHealth, maxHealth);
        shieldBar?.SetHealth(currentShield, maxShield);

        this.gunDatabase = gunDatabase;
        ActivateGun(type);
        animatorController.SetGunType(type);
        animatorController.PlayShootAnimation();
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

    public void StopStrafing() => animatorController.StopStrafing();
    public void StrafeRight() => animatorController.PlayStrafeRightAnimation();
    public void StrafeLeft() => animatorController.PlayStrafeLeftAnimation();

    public void PlayMuzzleFlash()
    {
        if (muzzleFlashRenderer != null)
            muzzleFlashRenderer.enabled = true;
    }

    public virtual void TakeDamage(int amount)
    {
        int remaining = amount;
        foreach (var hitReaction in hitReactions)
        {
            hitReaction.OnHit(amount, gameObject);
        }
        if (currentShield > 0)
        {
            int absorbed = Mathf.Min(currentShield, remaining);
            currentShield -= absorbed;
            remaining -= absorbed;
            shieldBar?.SetHealth(currentShield, maxShield);
        }

        if (remaining > 0 && currentArmor > 0)
        {
            int absorbed = Mathf.Min(currentArmor, remaining);
            currentArmor -= absorbed;
            remaining -= absorbed;
        }

        if (remaining > 0)
        {
            currentHealth -= remaining;
            healthBar?.SetHealth(currentHealth, maxHealth);

            // ✅ Trigger hit animation if damage is significant
            if (remaining >= hitReactionThreshold)
                animatorController.PlayHitAnimation();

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
       // animatorController.PlayDeathAnimation();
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
