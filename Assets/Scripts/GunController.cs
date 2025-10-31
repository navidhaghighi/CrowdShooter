using System;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public static GunController Instance;

    public enum GunType { Pistol, Shotgun, AK47, Laser }
    public GunType currentGun = GunType.Pistol;
    public int upgradeLevel = 0;

    public float fireInterval = 0.3f;
    public int baseDamage = 1;
    private float timer;

    public AudioSource audioSource;
    public CombatUnitManager unitManager;
    public FXPoolManager fxPool;
    public Action<GunType> onGunChanged;

    void Awake() => Instance = this;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= fireInterval)
        {
            int unitsFired = 0;

            foreach (var unit in unitManager.GetAllUnits())
            {
                if (unit == null) continue;
                TryFire(unit);
                unitsFired++;
            }
            PlayGunShotAudio(unitsFired);

            timer = 0f;
        }
    }

    void TryFire(CombatUnit unit)
    {
        float unitX = unit.transform.position.x;
        float unitZ = unit.transform.position.z;

        var target = TargetingSystem2D.ResolveFrontmostTarget(unitX);

        // Reject targets behind the unit
        if (target != null && target.Position.z < unitZ)
        {
            target = null;
        }

        // Always spawn bullet trail forward
        Vector3 trailEnd = unit.firePoint.position + Vector3.forward * 10f;
        fxPool.SpawnBulletTrail(unit.firePoint.position);

        // Spawn hit FX only if valid target exists
        if (target != null)
        {
            int damage = baseDamage + upgradeLevel;
            target.TakeDamage(damage);
            fxPool.SpawnHitFX(target.Position);
            Debug.LogWarning("this unit is firing : " + unit.name + " target position " + target.Position);
        }
    }


    void PlayGunShotAudio(int unitsFired)
    {
        if (unitsFired == 0) return;

        float volume = Mathf.Clamp01(unitsFired / 10f); // scale volume up to 10 units
        float pitch = Mathf.Lerp(1f, 1.2f, Mathf.Clamp01(unitsFired / 10f)); // optional pitch boost

        switch (currentGun)
        {
            case GunType.Pistol:
                SoundManager.Instance.PlayThroughSource(audioSource, "pistol_fire", volume, true, pitch);

                break;
            case GunType.AK47:
                SoundManager.Instance.PlayThroughSource(audioSource, "rifle_fire", volume, true, pitch);

                break;
        }
    }


    public void ApplyUpgrade(int amount)
    {
        upgradeLevel += amount;
        Debug.Log($"Gun upgraded to level {upgradeLevel}");
    }

    public void ChangeGun(GunType newGun)
    {
        currentGun = newGun;
        upgradeLevel = 0;
        Debug.Log($"Gun changed to {newGun}");
        onGunChanged?.Invoke(newGun);
    }

    public void OnGateActivated(GateActivationPayload payload)
    {
        if (payload.gateInfo is ChangeGunInfo)
            ChangeGun((GunType)payload.soldierDelta);
    }
}
