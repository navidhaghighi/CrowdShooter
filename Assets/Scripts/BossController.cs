using System;
using System.Collections;
using System.Linq;
using UnityEngine;

public class BossController : MonoBehaviour, ITargetable, IAttackHappenedReaction
{
    public int CurrentHealth => currentHealth;
    [SerializeField] private int currentHealth = 100;
    private Animator animator;

    [SerializeField] private MonoBehaviour[] hitReactionSources;
    private IHitReaction[] hitReactions;

    [SerializeField] private MonoBehaviour[] healthValueChangeReactionSources;
    private IHealthValueChangedReaction[] healthValueChangeReactions;

    public Vector3 Position => transform.position;
    public bool IsActiveTarget => gameObject.activeSelf && currentHealth > 0;
    private float cachedWidth;
    public float Width => cachedWidth;

    public bool IsFinished => currentHealth <= 0;
    public bool IsSuccessful => currentHealth <= 0;

    [Header("Attack Settings")]
    [SerializeField] private float attackRadius = 5f;   // radius around stomp
    [SerializeField] private int attackDamage = 10;     // damage dealt to soldiers
    [SerializeField] private string soldierHerdKey = "SoldierHerd"; // identifier in LevelContext
    [SerializeField] private float attackCooldown = 2f; // delay before next attack

    [SerializeField] private MonoBehaviour[] enemyAttackReactionSources;
    private IAttackInitiatedReaction[] enemyAttackReactions;

    [SerializeField] private MonoBehaviour[] bossEventReactionSources;
    private IBossEvents[] bossEventReactions;

    private Action onBossDied;

    private void Awake()
    {
        bossEventReactions = Array.ConvertAll(bossEventReactionSources, x => x as IBossEvents);
        healthValueChangeReactions = Array.ConvertAll(healthValueChangeReactionSources, x => x as IHealthValueChangedReaction);
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IHitReaction);
        enemyAttackReactions = Array.ConvertAll(enemyAttackReactionSources, x => x as IAttackInitiatedReaction);

        LevelContext.Instance.RegisterObject("Boss", this);
        animator = GetComponent<Animator>();
        TargetingSystem2D.RegisterTarget(this);

        var renderer = GetComponentInChildren<Renderer>();
        cachedWidth = renderer != null ? renderer.bounds.size.x : 0f;
    }


    public IEnumerator AttackRoutine()
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(soldierHerdKey);
        bool isWalking = false;

        while (IsActiveTarget)
        {
            yield return new WaitForSeconds(0.5f);

            if (herd == null)
            {
                Debug.LogWarning("BossController: No SoldierHerdController found in LevelContext!");
                yield break;
            }

            var soldiers = herd.GetAllSoldiers().ToList();
            if (soldiers.Count == 0) continue;

            var closest = soldiers
                .OrderBy(s => Vector3.Distance(Position, s.transform.position))
                .FirstOrDefault();

            if (closest == null) continue;

            float dist = Vector3.Distance(Position, closest.transform.position);

            if (dist <= attackRadius)
            {
                // ✅ Initiate attack (animation/FX layer will handle timing)
                foreach (var reaction in enemyAttackReactions)
                    reaction.OnAttack();

                // ✅ Stop walking if we were walking
                if (isWalking)
                {
                    foreach (var ev in bossEventReactions)
                        ev.StoppedWalking();
                    isWalking = false;
                }

                // Wait until OnAttackHappened() is called by animation event
                yield return new WaitForSeconds(attackCooldown);
            }
            else
            {
                // ✅ Not in range: walk toward closest soldier
                WalkTowards(closest.transform.position);

                if (!isWalking)
                {
                    foreach (var ev in bossEventReactions)
                        ev.StartedWalking();
                    isWalking = true;
                }
            }
        }

        if (isWalking)
        {
            foreach (var ev in bossEventReactions)
                ev.StoppedWalking();
        }
    }

    private void WalkTowards(Vector3 targetPos)
    {
        // Direction to target
        Vector3 direction = (targetPos - transform.position).normalized;
        direction.y = 0f; // keep rotation flat on the ground plane

        // Smoothly rotate towards target
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        }

        // Move forward towards target
        float step = 30f * Time.deltaTime; // boss speed
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);
    }


    private void DamageNearbySoldiers()
    {
        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(soldierHerdKey);
        if (herd == null)
        {
            Debug.LogWarning("BossController: No SoldierHerdController found in LevelContext!");
            return;
        }

        foreach (var soldier in herd.GetAllSoldiers().ToList())
        {
            float dist = Vector3.Distance(Position, soldier.transform.position);
            if (dist <= attackRadius)
            {
                soldier.TakeDamage(attackDamage);
                Debug.Log($"Boss stomp damaged {soldier.name} for {attackDamage}!");
            }
        }
    }

    public void RegisterDieAction(Action onBossDied) => this.onBossDied = onBossDied;

    public void TakeDamage(int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        currentHealth -= amount;

        foreach (var reaction in hitReactions)
            reaction.OnHit(amount, gameObject);

        foreach (var reaction in healthValueChangeReactions)
            reaction.OnHealthValueChanged(currentHealth);

        Debug.Log($"Boss took {amount} damage! Current health: {currentHealth}");
        if (currentHealth <= 0) Die();
    }

    public void Die()
    {

        foreach (var ev in bossEventReactions)
            ev.Died();
        onBossDied?.Invoke();
        Debug.Log("Boss defeated!");
        TargetingSystem2D.UnregisterTarget(this);
    }

    public bool CanBeTargetedBy(float shooterZ) => IsActiveTarget;
    public string GetName() => gameObject.name;

    public void Run() => StartCoroutine(AttackRoutine());
    public void Reset() => Run();

    // ✅ Called externally (e.g. animation event) when stomp impact occurs
    public void OnAttackHappened()
    {
        DamageNearbySoldiers();
    }
}
