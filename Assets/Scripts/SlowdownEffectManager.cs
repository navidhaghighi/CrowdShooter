using System.Collections;
using UnityEngine;

public class SlowdownEffectManager : MonoBehaviour
{
    public static SlowdownEffectManager Instance { get; private set; }
    private Coroutine slowdownRoutine;

    private void Awake() => Instance = this;

    [SerializeField] private MonoBehaviour[] enemyEffectReactionSources;
    private IEnemyEffectReaction[] enemyEffectReactions;

    private void Start()
    {
        enemyEffectReactions = new IEnemyEffectReaction[enemyEffectReactionSources.Length];
        for (int i = 0; i < enemyEffectReactionSources.Length; i++)
        {
            enemyEffectReactions[i] = enemyEffectReactionSources[i] as IEnemyEffectReaction;
        }
    }

    public void ActivateSlowdown(float duration, float slowSpeed)
    {
        if (slowdownRoutine != null)
            StopCoroutine(slowdownRoutine);

        foreach (var item in enemyEffectReactions)
        {
            item?.OnEffectActivated(new SlowdownEffect());
        }

        // 🔴 Start continuous flash when slowdown activates
        ScreenFlash.Instance.StartContinuousFlash(Color.yellow, 0.2f, 0.2f);

        slowdownRoutine = CoroutineManager.Instance. StartCoroutine(SlowdownTimer(duration, slowSpeed));
    }

    private IEnumerator SlowdownTimer(float duration, float slowSpeed)
    {
        EnemyManager.Instance.SetSpeed(slowSpeed);
        GateManager.Instance.SetGateSpeed(slowSpeed);
        EnemyManager.Instance.ApplyStatusEffectToAll(GunEffectType.Slow);

        yield return new WaitForSeconds(duration);

        foreach (var item in enemyEffectReactions)
        {
            item?.OnEffectExpired(new SlowdownEffect());
        }

        // 🟢 Stop flash when slowdown expires
        ScreenFlash.Instance.StopFlash();

        EnemyManager.Instance.ResetSpeed();
        GateManager.Instance.ResetGateSpeed();
        EnemyManager.Instance.RemoveStatusEffectFromAll(GunEffectType.Slow);
    }
}