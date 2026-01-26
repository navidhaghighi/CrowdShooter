using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HerdEffectManager : MonoBehaviour, IGunChangeReaction, IGunShotTarget
{
    public static HerdEffectManager Instance;

    // Entry = effect + the herd it activated on (if any)
    private class HerdEffectEntry
    {
        public IHerdEffect Effect;
        public EnemyHerdController Herd; // set when the effect first activates on a herd
    }

    private readonly List<HerdEffectEntry> activeEffects = new();
    [SerializeField] private HerdEffectUIManager uiManager;

    // Inspector-wired reactions
    [SerializeField] private MonoBehaviour[] herdEffectReactionSources;
    private IHerdEffectReaction[] herdEffectReactions;

    private void Awake()
    {
        Instance = this;
        herdEffectReactions = System.Array.ConvertAll(herdEffectReactionSources, x => x as IHerdEffectReaction);
    }

    // ---------------------------
    // IGunChangeReaction
    // ---------------------------
    public void OnGunInitialized(GunController.GunType gunType) { }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        // Clear old UI (effects list will be replaced)
        foreach (var entry in activeEffects.ToList())
            uiManager?.RemoveEffect(entry.Effect);

        activeEffects.Clear();

        var gunData = GunController.Instance.gunDatabase.GetGun(newGunType);
        switch (gunData.effectType)
        {
            case GunEffectType.Stun:
                {
                    var stun = new HerdStunEffect(gunData.threshold, gunData.effectDuration);
                    activeEffects.Add(new HerdEffectEntry { Effect = stun, Herd = null });
                    uiManager?.ShowEffect(stun);
                    break;
                }
            case GunEffectType.Slow:
                {
                    var slow = new HerdSlowEffect(gunData.effectDuration, gunData.effectStrength);
                    activeEffects.Add(new HerdEffectEntry { Effect = slow, Herd = null });
                    uiManager?.ShowEffect(slow);
                    break;
                }
                // add other effect types here (Burn, Poison, etc.)
        }

        StartCoroutine(FadeOutAfterDuration(activeDuration));
    }

    private System.Collections.IEnumerator FadeOutAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        foreach (var entry in activeEffects.ToList())
        {
            uiManager?.RemoveEffect(entry.Effect);

            // If the effect had activated on a specific herd, notify expiration for that herd
            if (entry.Herd != null)
                NotifyExpired(entry.Effect, entry.Herd);
        }

        activeEffects.Clear();
    }

    // ---------------------------
    // IGunShotTarget
    // ---------------------------
    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        var enemy = target as EnemyController;
        if (enemy == null) return;

        AddDamage(damage, enemy);
        uiManager?.UpdateEffects(activeEffects.Select(e => e.Effect).ToList());
    }

    // ---------------------------
    // IGunShotReaction
    // ---------------------------
    public void OnGunShot(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        // No specific target/herd here, so this only contributes damage/threshold; activation will occur when we have a target in OnGunShotTarget
        AddDamage(damage, null);
    }

    // ---------------------------
    // Effect lifecycle tick
    // ---------------------------
    public float GetSpeedMultiplier(float deltaTime)
    {
        float mult = 1f;

        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var entry = activeEffects[i];
            entry.Effect.Update(deltaTime);

            if (entry.Effect.IsExpired)
            {
                uiManager?.RemoveEffect(entry.Effect);

                // Notify expiration for the herd it affected (if any)
                if (entry.Herd != null)
                    NotifyExpired(entry.Effect, entry.Herd);

                activeEffects.RemoveAt(i);
            }
            else
            {
                mult *= entry.Effect.GetSpeedMultiplier();
            }
        }

        uiManager?.UpdateEffects(activeEffects.Select(e => e.Effect).ToList());
        return mult;
    }

    // ---------------------------
    // Damage accumulation + activation
    // ---------------------------
    private void AddDamage(float amount, EnemyController targetEnemy)
    {
        EnemyHerdController targetHerd = null;

        if (targetEnemy != null)
        {
            // Resolve which herd owns this enemy
            targetHerd =targetEnemy.OwningHerd;
        }

        foreach (var entry in activeEffects)
        {
            bool wasActive = entry.Effect.Activated;

            entry.Effect.OnDamage(amount);

            // Activate once, and bind the herd context at first activation
            if (!wasActive && entry.Effect.Activated && targetHerd != null)
            {
                entry.Herd = targetHerd;
                NotifyActivated(entry.Effect, entry.Herd);
            }
        }
    }

    // ---------------------------
    // Notifications via inspector reactions
    // ---------------------------
    private void NotifyActivated(IHerdEffect effect, EnemyHerdController herd)
    {
        foreach (var reaction in herdEffectReactions)
            reaction?.OnEffectActivated(effect, herd);
    }

    private void NotifyExpired(IHerdEffect effect, EnemyHerdController herd)
    {
        foreach (var reaction in herdEffectReactions)
            reaction?.OnEffectExpired(effect, herd);
    }


}