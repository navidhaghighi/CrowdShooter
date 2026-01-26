using UnityEngine;
using System.Collections;

public class ShieldEffectManager : MonoBehaviour
{
    public static ShieldEffectManager Instance { get; private set; }

    [SerializeField] private ShieldController shieldController;

    private float currentDuration;

    [SerializeField] private MonoBehaviour[] enemyEffectReactionSources;
    private IEnemyEffectReaction[] enemyEffectReactions;

    private Coroutine shieldRoutine;

    private void Awake()
    {
        Instance = this;

        // Cache interfaces
        enemyEffectReactions = new IEnemyEffectReaction[enemyEffectReactionSources.Length];
        for (int i = 0; i < enemyEffectReactionSources.Length; i++)
        {
            enemyEffectReactions[i] = enemyEffectReactionSources[i] as IEnemyEffectReaction;
        }
    }

    public void ActivateShield(float duration, float maxDuration)
    {
        currentDuration = Mathf.Min(duration, maxDuration);
        shieldController.ActivateShield(currentDuration);

        // Notify activation
        var effect = new ShieldEffect();
        foreach (var item in enemyEffectReactions)
        {
            item?.OnEffectActivated(effect);
        }

        // Restart coroutine
        if (shieldRoutine != null) StopCoroutine(shieldRoutine);
        shieldRoutine = StartCoroutine(ShieldLifetime(effect));
    }

    public void ExtendShield(float bonus, float maxDuration)
    {
        currentDuration = Mathf.Min(currentDuration + bonus, maxDuration);
        shieldController.ActivateShield(currentDuration);

        // Restart coroutine with new duration
        var effect = new ShieldEffect();
        if (shieldRoutine != null) StopCoroutine(shieldRoutine);
        shieldRoutine = StartCoroutine(ShieldLifetime(effect));
    }

    private IEnumerator ShieldLifetime(ShieldEffect effect)
    {
        yield return new WaitForSeconds(currentDuration);

        // Notify expiration
        foreach (var item in enemyEffectReactions)
        {
            item?.OnEffectExpired(effect);
        }

        shieldRoutine = null;
    }
}