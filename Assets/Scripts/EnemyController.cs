using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.VFX;

public class EnemyController : MonoBehaviour, ITargetable
{

    public Transform bloodSplashHitPosition;
    [SerializeField] private MonoBehaviour[] hitReactionSources;
    [SerializeField] private MonoBehaviour[] deathReactionSources;

    private IHitReaction[] hitReactions;
    private IDeathReaction[] deathReactions;

    private bool reachedTargetZ = false;
    public bool HasReachedTargetZ() => reachedTargetZ;

    [Header("Bomb Logic")]
    public GameObject bombPrefab; // assign in inspector
    public float bombDropCooldown = 5f;
    private float bombDropTimer = 0f;

    private bool running;
    private bool movementLocked;
    public bool IsMovementLocked() => movementLocked;
    public bool CanBeTargetedBy(float shooterZ) => IsActiveTarget;
    public bool IsActiveTarget => gameObject.activeSelf;
    public float Width => 1.8f;
    public Vector3 Position => transform.position;

    [Header("Combat")]
    public int damage = 1;
    public int maxHealth = 3;
    private int currentHealth;
    public float attackRange = 4f;
    public float attackCooldown = 1f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRadius = 100f;
    public float separationRadius = 2f;
    public float separationStrength = 8f;

    private Transform currentTarget;

    [Header("Visuals")]
    public HealthBar healthBar;
    public Animator animator;

    private bool dead;
    private bool inCombat;
    private float targetCheckTimer;
    private const float targetCheckInterval = 0.5f;
    private Action<EnemyController> onDied;

    [Header("Explosion")]
    public float detonationRange = 2f;
    public float detonationDelay = 1f;
    public float explosionRadius = 3f;
    public int explosionDamage = 3;

    void Awake()
    {
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IHitReaction);
        deathReactions = Array.ConvertAll(deathReactionSources, x => x as IDeathReaction);
    }


    void Start()
    {
        currentHealth = maxHealth;
        healthBar?.SetHealth(currentHealth, maxHealth);
    }

    void Update()
    {
        if (dead) return;

        targetCheckTimer -= Time.deltaTime;
        if (targetCheckTimer <= 0f)
        {
            targetCheckTimer = targetCheckInterval;
            HandleTargeting();
        }

        bombDropTimer -= Time.deltaTime;
        if (bombDropTimer <= 0f)
        {
            TryDropBomb();
        }
    }

    public string GetName() => gameObject.name;

    public void Initialize(Action<EnemyController> onDiedCallback)
    {
        onDied = onDiedCallback;
    }

    void HandleTargeting()
    {
        currentTarget = PickRandomTarget();
    }


    public void ApplyMovement(Vector3 moveVector)
    {
        Vector3 newPos = transform.position + moveVector;
        newPos.y = transform.position.y;
        transform.position = newPos;

        FaceDirection(moveVector);

        if (!running)
            animator?.SetBool("Run", true);

        running = true;
    }

    public Transform GetTarget() => currentTarget;

    private void FaceDirection(Vector3 moveVector)
    {
        if (moveVector == Vector3.zero) return;

        Vector3 lookDirection = new Vector3(moveVector.x, 0f, moveVector.z);
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }

    Transform PickRandomTarget()
    {
        var units = CombatUnitManager.Instance.GetAllUnits();
        if (units == null || units.Count == 0) return null;

        // ✅ Filter for visible soldiers and heroes
        var visibleUnits = units.Where(u =>
        {
            if (u is Soldier s)
                return s.gameObject.activeSelf && s.IsVisible(); // define IsVisible()
            return u is Hero h && h.gameObject.activeSelf;
        }).ToList();

        if (visibleUnits.Count == 0) return null;

        int index = UnityEngine.Random.Range(0, visibleUnits.Count);
        return visibleUnits[index].transform;
    }



    public void TakeDamage(int amount)
    {

        foreach (var reaction in hitReactions)
            reaction?.OnHit(amount,bloodSplashHitPosition.gameObject);

        animator?.SetTrigger("Hit");
        currentHealth -= amount;
        healthBar?.SetHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(HandlePushback());
        }
    }

    IEnumerator HandlePushback()
    {
        movementLocked = true;

        if (currentTarget != null)
        {
            Vector3 pushDir = (transform.position - currentTarget.position);
            pushDir.y = 0f;
            pushDir = pushDir.normalized;

            float pushDistance = 1.5f;
            float pushDuration = 0.2f;

            Vector3 startPos = transform.position;
            Vector3 targetPos = startPos + pushDir * pushDistance;

            float elapsed = 0f;
            while (elapsed < pushDuration)
            {
                transform.position = Vector3.Lerp(startPos, targetPos, elapsed / pushDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPos;
        }

        yield return new WaitForSeconds(0.5f);
        movementLocked = false;
    }

    void TryDropBomb()
    {
        if (currentTarget == null || IsDead()) return;
        if (reachedTargetZ == false)
        {
            float zDistance = Mathf.Abs(transform.position.z - currentTarget.position.z);
            if (zDistance > detonationRange) return;
        }

        reachedTargetZ = true; // ✅ Stop movement once close enough
        StartCoroutine(DropAndDetonateBomb());
        bombDropTimer = bombDropCooldown;

    }
    IEnumerator ThrowBombArc(Vector3 target)
    {
        GameObject bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        float duration = 0.5f;
        float elapsed = 0f;

        Vector3 start = transform.position;
        Vector3 end = target;
        float arcHeight = 2f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            Vector3 mid = Vector3.Lerp(start, end, t);
            mid.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            bomb.transform.position = mid;

            elapsed += Time.deltaTime;
            yield return null;
        }

        bomb.transform.position = end;

        // ✅ Start countdown after landing
        Bomb bombScript = bomb.GetComponent<Bomb>();
        if (bombScript != null)
        {
            bombScript.BeginCountdown();
        }
    }



    IEnumerator DropAndDetonateBomb()
    {
        animator?.SetBool("Run", false);
        running = false;
        movementLocked = true;

        animator?.SetTrigger("IgniteBomb");

        if (bombPrefab != null && currentTarget != null)
        {
            Vector3 targetPos = currentTarget.position;
            targetPos.y = transform.position.y; // keep bomb grounded
            StartCoroutine(ThrowBombArc(targetPos));
        }

        yield return new WaitForSeconds(detonationDelay + 0.1f);

        movementLocked = false;
    }



    void Die()
    {
        foreach (var reaction in deathReactions)
            reaction?.OnDeath();

        dead = true;
        animator?.Play("Death");
        StartCoroutine(DieRoutine());
    }

    IEnumerator DieRoutine()
    {
        yield return new WaitForSeconds(2f);
        onDied?.Invoke(this);
    }

    public bool IsDead() => dead;
    public bool IsInCombat() => inCombat;
}
