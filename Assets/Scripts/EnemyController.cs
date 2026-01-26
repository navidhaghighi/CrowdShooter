using Ilumisoft.HealthSystem;
using System;
using System.Linq;
using UnityEngine;

public class EnemyController : MonoBehaviour, ITargetable
{
    public int CurrentHealth => currentHealth;
    public const string soldiierHerdId = ContextObjectKeys.soldierHerdKey;
    [SerializeField] private MonoBehaviour[] selfExplodeReactionSources;
    private ISelfExplodeReaction[] selfExplodeReaction;

    [SerializeField] private MonoBehaviour[] hitReactionSources;
    private IHitReaction[] hitReactions;
    [SerializeField] private MonoBehaviour[] deathReactionSources;
    private IDeathReaction[] deathReactions;

    [SerializeField] private MonoBehaviour[] statusEffectReactionSources;
    private IStatusEffectReaction[] statusEffectReactions;

    public EnemyHerdController OwningHerd { get; set; }


    [SerializeField] private MonoBehaviour[] healthValueChangeReactionSources;
    private IHealthValueChangedReaction[] healthValueChangeReactions;
    [Header("Explosion Settings")]
    public GameObject explosionFXPrefab;
    public float detonationRange = 2f;
    public float explosionRadius = 3f;
    public int explosionDamage = 3;


    [Header("Visuals")]
    public Animator animator;

    private bool dead;
    private Action<EnemyController> onDied;

    public bool IsDead() => dead;
    public bool IsActiveTarget => gameObject.activeSelf;
    public Vector3 Position => transform.position;

    private float cachedWidth;
    [SerializeField]
    private float moveSpeed = 5f;
    public float Width => cachedWidth;

    public int maxHealth = 20;   // you can tune this per enemy type
    private int currentHealth;
    public Renderer enemyRenderer;

    void Awake()
    {
        statusEffectReactions = Array.ConvertAll(statusEffectReactionSources, x => x as IStatusEffectReaction);
        healthValueChangeReactions = Array.ConvertAll(healthValueChangeReactionSources, x => x as IHealthValueChangedReaction);
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IHitReaction);
        deathReactions = Array.ConvertAll(deathReactionSources, x => x as IDeathReaction);
        selfExplodeReaction = Array.ConvertAll(selfExplodeReactionSources, x => x as ISelfExplodeReaction);

        currentHealth = maxHealth; // initialize health

        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            enemyRenderer = renderer;
            cachedWidth = renderer.bounds.size.x;
        }
        else
            cachedWidth = 0f;
    }

    public int GetCoinsForKill()
    {
        return 10;
    }

 
    public void ResetEnemy()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child != null)
                child.gameObject.SetActive(true);
        }
        suicideRunActive = false;
        dead = false;
        currentHealth = maxHealth;
        animator.SetBool("Run", true);
    }


    public void TakeDamage(int amount)
    {
        if (gameObject == null || gameObject != null && gameObject.activeSelf == false)
            return;
        foreach (var hitReaction in hitReactions)
        {
            hitReaction.OnHit(amount, gameObject);
        }

        currentHealth -= amount;

        foreach (var healthReaction in healthValueChangeReactions)
        {
            healthReaction.OnHealthValueChanged(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }


    void Start()
    {
        animator?.SetBool("Run", true); // Always running visually
    }

    public void Initialize(Action<EnemyController> onDiedCallback)
    {
        onDied = onDiedCallback;
    }



    public bool suicideRunActive = false;
    private Transform suicideTarget;

    private float suicideTimer = 0f;
    private float suicideDuration = 3.5f; // randomize between 3–4 if you want

    public void BeginSuicideRun(Transform target)
    {
        suicideRunActive = true;
        suicideTarget = target;
        suicideTimer = 0f;
    }

    void Update()
    {
        if (suicideRunActive)
        {
            suicideTimer += Time.deltaTime;

            // ✅ If timer exceeded → explode regardless
            if (suicideTimer >= suicideDuration)
            {
                Explode();
                suicideRunActive = false;
                return;
            }

            // ✅ If target is gone → explode immediately
            if (suicideTarget == null)
            {
                Explode();
                suicideRunActive = false;
                return;
            }

            // ✅ Otherwise run toward target
            Vector3 dir = (suicideTarget.position - transform.position);
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.001f)
            {
                dir.Normalize();
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    suicideTarget.position,
                    moveSpeed * Time.deltaTime
                        );

                // Face the soldier
                 Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 30f * Time.deltaTime);
                // Explode when close enough
                if (Vector3.Distance(transform.position, suicideTarget.position) <= 0.5f)
                {
                    Explode();
                    suicideRunActive = false;
                }
            }
        }
        else
        {
            // No forward movement here — herd handles that.
            // Just rotate to face the herd's travel direction (-Z).
            Vector3 velocityDir = new Vector3(0f, 0f, -1f);

            if (velocityDir.sqrMagnitude > 0.0001f)
            {
                Quaternion lookRot = Quaternion.LookRotation(velocityDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 10f * Time.deltaTime);
            }
        }

    }



    public void Explode()
    {
        if (dead) return;
        dead = true;

        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(soldiierHerdId);
        var units = herd?.GetAllSoldiers();
        if (units != null && units.Count > 0)
        {
            // Filter units within explosion radius
            var candidates = units
                .Where(u => u != null && Vector3.Distance(transform.position, u.transform.position) <= explosionRadius)
                .ToList();

            if (candidates.Count > 0)
            {
                // Sort by lowest current health first
                var ordered = candidates
                    .OrderBy(u => u is Soldier s ? s.CurrentHealth : int.MaxValue)
                    .ToList();

                int remainingDamage = explosionDamage;

                foreach (var target in ordered)
                {
                    if (remainingDamage <= 0) break;

                    var soldier = target as Soldier;
                    var damageable = target.GetComponent<IDamageable>();
                    if (damageable == null) continue;

                    // Determine how much we can apply to this soldier (only up to their remaining health)
                    int targetHealth = soldier != null ? soldier.CurrentHealth : remainingDamage;
                    int applied = Mathf.Min(remainingDamage, targetHealth);

                    damageable.TakeDamage(applied);
                    remainingDamage -= applied;
                }
            }

            // Trigger self‑explode reactions
            foreach (var selfExplode in selfExplodeReaction)
            {
                selfExplode.OnExplode(gameObject);
            }
        }

        Die();
    }


    public string GetName() => gameObject.name;
    public Vector3 GetPosition() => transform.position;



    public void Die()
    {

        foreach (var deathReaction in deathReactions)
        {
            deathReaction.OnDeath();
        }
        TargetingSystem2D.UnregisterTarget(this);
        onDied?.Invoke(this);
    }

    public bool CanBeTargetedBy(float shooterZ)
    {
        return !dead && Position.z > shooterZ;
    }

    public void TakeDamage(int amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        this.TakeDamage(amount);
    }

    // ✅ New methods for status effects
    public void ApplyStatusEffect(GunEffectType effect)
    {
        foreach (var reaction in statusEffectReactions)
            reaction.OnEffectApplied(effect, gameObject);
    }

    public void RemoveStatusEffect(GunEffectType effect)
    {
        foreach (var reaction in statusEffectReactions)
            reaction.OnEffectRemoved(effect, gameObject);
    }

}
