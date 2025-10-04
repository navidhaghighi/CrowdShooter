using System;
using UnityEngine;

public class Soldier : MonoBehaviour
{
    public event Action<Soldier> OnSoldierDied;

    public bool isStartingSoldier = false;
    public HealthBar healthBar; // Assign via prefab or dynamically
    public int maxHealth = 100;
    private int currentHealth;

    private bool gunInitialized = false;
    [Header("Weapon Setup")]
    public Transform weaponHolder; // Assign in prefab
    private GameObject currentWeapon;
    private Gun currentGun;
    private GunController.GunType currentGunType;
    public void Initialize(GunController.GunType type, GameObject weaponPrefab,GunDatabase gunDatabase,Action<Soldier> onSoldierDied)
    {
        this.OnSoldierDied += onSoldierDied;
        if (currentGun != null)
            Destroy(currentGun.gameObject);

        if (weaponPrefab != null && weaponHolder != null)
        {
            currentHealth = maxHealth;
            healthBar?.SetMaxHealth(maxHealth);
            healthBar?.SetHealth(currentHealth);

            GameObject gunObj = Instantiate(weaponPrefab, weaponHolder);
            currentGun = gunObj.GetComponent<Gun>();
            currentWeapon = gunObj;
            var gunData = gunDatabase.GetGun(type);
            currentGun?.Initialize(gunData, gunObj.transform);

        }
        gunInitialized = true;
    }

    public void TickGun(float deltaTime)
    {
        if (currentGun != null&&gunInitialized)
            currentGun.Tick(deltaTime, transform.position, transform.forward);
    }

    public void SetGunType(GunController.GunType type, GameObject weaponPrefab)
    {
        gunInitialized = false;
        currentGunType = type;
        Debug.Log($"Soldier gun changed to {type} and this is current wearpon"+currentWeapon);
        // Destroy old weapon if exists
        if (currentWeapon != null)
        {
            Destroy(currentWeapon);
        }

        // Instantiate new weapon
        if (weaponPrefab != null && weaponHolder != null)
        {
            currentWeapon = Instantiate(weaponPrefab, weaponHolder);
            currentGun = currentWeapon.GetComponent<Gun>();
        }
    }

    public GunController.GunType GetGunType()
    {
        return currentGunType;
    }


    // Optional: placeholder for damage logic
    public void TakeDamage(int amount)
    {
        // TODO: Implement health and death
        currentHealth-=amount;
        healthBar.SetHealth(currentHealth);
        if(currentHealth<=0)
        {
            Die();
        }
    }
    public void Die()
    {
        OnSoldierDied?.Invoke(this); // Notify listeners
        Destroy(gameObject);
    }

}
