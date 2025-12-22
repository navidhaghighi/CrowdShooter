using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HerdEffectManager : MonoBehaviour, IGunChangeReaction, IGunShotReaction,IGunShotTarget
{
    public static HerdEffectManager Instance;

    private readonly List<IHerdEffect> activeEffects = new();
    [SerializeField] private HerdEffectUIManager uiManager;

    private void Awake()
    {
        Instance = this;
    }

    // ---------------------------
    // IGunChangeReaction
    // ---------------------------
    public void OnGunInitialized(GunController.GunType gunType)
    {
        // Optional: setup initial state if needed
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        // Clear old effects/UI
        foreach (var effect in activeEffects.ToList())
        {
            uiManager?.RemoveEffect(effect);
        }
        activeEffects.Clear();

        // Spawn new effects based on gun type
        var gunData = GunController.Instance.gunDatabase.GetGun(newGunType);
        switch (gunData.effectType)
        {
            case GunEffectType.Stun:
                var stun = new HerdStunEffect(gunData.threshold, gunData.effectDuration);
                activeEffects.Add(stun);
                uiManager?.ShowEffect(stun);
                break;

            case GunEffectType.Slow:
                var slow = new HerdSlowEffect(gunData.effectDuration, gunData.effectStrength);
                activeEffects.Add(slow);
                uiManager?.ShowEffect(slow);
                break;

                // add other effect types here (Burn, Poison, etc.)
        }

        // Schedule fade‑out of all UI after duration
        StartCoroutine(FadeOutAfterDuration(activeDuration));
    }

    private System.Collections.IEnumerator FadeOutAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        foreach (var effect in activeEffects.ToList())
        {
            uiManager?.RemoveEffect(effect);
        }
        activeEffects.Clear();
    }

    public void OnGunShotTarget(ITargetable target, int damage)
    {
        var enemy = target as EnemyController;
        if (enemy == null) return;

        // Apply damage to all active effects
        AddDamage(damage);

        // Update UI immediately
        uiManager?.UpdateEffects(activeEffects);
    }



    // ---------------------------
    // IGunShotReaction
    // ---------------------------
    public void OnGunShot(GunController.GunType gunType, Vector3 start, Vector3 forward, float distance)
    {
        // Every shot contributes damage to active effects
        int damage = DamageCalculator.CalculateDamage(GunController.Instance.gunDatabase, gunType, 1f);
        AddDamage(damage);
    }

    // ---------------------------
    // Effect lifecycle
    // ---------------------------
    public float GetSpeedMultiplier(float deltaTime)
    {
        float mult = 1f;
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            activeEffects[i].Update(deltaTime);

            if (activeEffects[i].IsExpired)
            {
                uiManager?.RemoveEffect(activeEffects[i]);
                activeEffects.RemoveAt(i);
            }
            else
            {
                mult *= activeEffects[i].GetSpeedMultiplier();
            }
        }

        uiManager?.UpdateEffects(activeEffects);
        return mult;
    }

    private void AddDamage(float amount)
    {
        foreach (var effect in activeEffects)
            effect.OnDamage(amount);
    }
}