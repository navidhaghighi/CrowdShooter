using System;
using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour, ITargetable
{

    public bool IsActiveTarget => gameObject.activeSelf; // ✅ Only target if in front of hero
    public float Width =>1.8f;
    public Vector3 Position => transform.position;

    [Header("Combat")]
    public int damage = 1;
    public int maxHealth = 3;
    private int currentHealth;
    public float attackRange = 4f;
    public float attackCooldown = 1f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRadius = 5f;
    public float separationRadius = 2f;
    public float separationStrength = 8f;

    [Header("Targeting")]
    public Transform currentTarget;
    public Transform defaultTarget;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public HealthBar healthBar;
    public Animator animator;
    public HitFlash hitFlash;

    private bool dead;
    private bool inCombat;
    private float targetCheckTimer;
    private const float targetCheckInterval = 0.5f;
    private Action<EnemyController> onDied;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);
    }

    public string GetName()
    {
        return gameObject.name;
    }
    public void Initialize(Action<EnemyController> onDiedCallback)
    {
        onDied = onDiedCallback;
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
    }

    void HandleTargeting()
    {
        Transform nearest = FindNearestTarget();
        currentTarget = nearest != null ? nearest : defaultTarget;
    }

    public void ApplyMovement(Vector3 moveVector)
    {
        transform.position += moveVector;
        FaceDirection(moveVector);
        animator?.Play("Run");
    }

    private void FaceDirection(Vector3 moveVector)
    {
        if (moveVector == Vector3.zero) return;
        spriteRenderer.flipX = moveVector.x < 0f;
    }

    public IEnumerator CombatRoutine(CombatUnit unit)
    {
        inCombat = true;
        animator?.Play("Idle");

        while (unit != null && !dead)
        {
            animator?.Play("Attack");
            yield return new WaitForSeconds(0.2f);
            unit.TakeDamage(damage);
            yield return new WaitForSeconds(attackCooldown);
        }

        inCombat = false;
    }

    Transform FindNearestTarget()
    {
        float closestDist = detectionRadius;
        Transform closest = null;

        foreach (var unit in CombatUnitManager.Instance.GetAllUnits())
        {
            if (unit == null) continue;
            float dist = Vector3.Distance(transform.position, unit.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = unit.transform;
            }
        }

        return closest;
    }

    public void TakeDamage(int amount)
    {
        hitFlash?.TriggerFlash();
        currentHealth -= amount;
        healthBar?.SetHealth(currentHealth);
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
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
