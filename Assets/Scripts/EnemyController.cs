using System;
using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour,IDamageable
{

    [SerializeField] private float zOffsetBuffer = 3f; // Enemies stop 3 units before front line


    [Header("Combat")]
    public int damage;
    public int maxHealth = 3;
    private int currentHealth;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRadius = 5f;
    public float separationRadius = 1f;
    public float separationStrength = 0.5f;

    [Header("Targeting")]
    private Transform currentTarget;
    public Transform defaultTarget;

    [Header("Visuals")]
    public GameObject deathEffect;
    public HealthBar healthBar;
    public AnimatorController animatorController;

    private bool isAttacking = false;

    private Action<EnemyController> onDied;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);
    }

    public void Initialize(Action<EnemyController> onDied)
    {
        this.onDied = onDied;
    }

    void Update()
    {
        HandleTargeting();
        HandleMovement();
        HandleAttack();
    }

    void HandleTargeting()
    {
        Transform nearest = FindNearestTarget();
        currentTarget = nearest != null ? nearest : defaultTarget;
    }


    void HandleMovement()
    {
        if (currentTarget == null) return;

        Vector3 direction = currentTarget.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;
        float frontLineZ = GetFrontLineZ();
        float targetZLimit = frontLineZ + zOffsetBuffer;

        // Calculate movement vector
        Vector3 move = direction.normalized * moveSpeed * Time.deltaTime;

        // Predict next position
        Vector3 nextPos = transform.position + move;

        // Clamp Z movement if enemy is too close to front line
        if (nextPos.z <= targetZLimit)
        {
            move.z = 0f; // Block forward Z movement
        }

        transform.position += move;

        if (distance > attackRange)
        {
            animatorController?.PlayWalkAnimation();
        }
        else
        {
            animatorController?.PlayShootAnimation();
            FaceTarget();
        }

        ApplySeparationWithZBuffer(targetZLimit);
    }

    float GetFrontLineZ()
    {
        float minZ = float.MaxValue;
        foreach (var unit in CombatUnitManager.Instance.GetAllUnits())
        {
            if (unit == null) continue;
            minZ = Mathf.Min(minZ, unit.transform.position.z);
        }
        return minZ;
    }





    void FaceTarget()
    {
        Vector3 lookDir = currentTarget.position - transform.position;
        lookDir.y = 0f;

        if (lookDir != Vector3.zero)
            transform.forward = lookDir.normalized;
    }



    void HandleAttack()
    {
        if (currentTarget == null || isAttacking) return;

        if (currentTarget != null)
        {
            Vector3 lookDir = currentTarget.position - transform.position;
            lookDir.y = 0f;
            if (lookDir != Vector3.zero)
                transform.forward = lookDir.normalized;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.position);
        if (distance <= attackRange)
        {
            CombatUnit unit = currentTarget.GetComponent<CombatUnit>();
            if (unit != null)
                StartCoroutine(AttackRoutine(unit));
        }
    }

    IEnumerator AttackRoutine(CombatUnit unit)
    {
        isAttacking = true;
        while (unit != null)
        {
            animatorController?.PlayShootAnimation();
            unit.TakeDamage(damage);
            yield return new WaitForSeconds(attackCooldown);
        }
        isAttacking = false;
    }

    void ApplySeparationWithZBuffer(float targetZLimit)
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, separationRadius);
        foreach (var col in nearby)
        {
            if (col.gameObject == gameObject || !col.CompareTag("Enemy")) continue;

            Vector3 away = transform.position - col.transform.position;
            away.y = 0f;

            Vector3 separation = new Vector3(away.x, 0f, 0f); // Lateral separation

            // Allow backward Z separation only if it keeps us in front of the buffer
            float proposedZ = transform.position.z + away.normalized.z * separationStrength * Time.deltaTime;
            if (proposedZ > targetZLimit)
            {
                separation.z = away.z;
            }

            transform.position += separation.normalized * separationStrength * Time.deltaTime;
        }
    }

    Transform FindNearestTarget()
    {
        float closestDist = detectionRadius;
        Transform closestSoldier = null;
        Transform closestHero = null;

        foreach (var unit in CombatUnitManager.Instance.GetAllUnits())
        {
            if (unit == null) continue;

            float dist = Vector3.Distance(transform.position, unit.transform.position);
            if (dist >= closestDist) continue;

            if (unit is Hero)
            {
                if (closestHero == null || dist < Vector3.Distance(transform.position, closestHero.position))
                {
                    closestHero = unit.transform;
                }
            }
            else
            {
                if (closestSoldier == null || dist < Vector3.Distance(transform.position, closestSoldier.position))
                {
                    closestSoldier = unit.transform;
                    closestDist = dist; // tighten radius to avoid unnecessary hero checks
                }
            }
        }

        return closestSoldier ?? closestHero;
    }


    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        healthBar?.SetHealth(currentHealth);
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        onDied?.Invoke(this);
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
