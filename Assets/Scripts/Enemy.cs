using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Combat")]
    public int damage;
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRadius = 5f;
    public Transform defaultTarget; // Optional: crowd root or dummy Z target
    private Transform currentTarget;
    private ApproachPlayer mover;

    [Header("Visuals")]
    public GameObject deathEffect;
    public HealthBar healthBar;

    private bool isAttacking = false;
    public float attackRange = 1.5f;
    private EnemySpawnInfo enemyData;

    private void Awake()
    {
        mover = GetComponent<ApproachPlayer>();
        mover.isEnemy = true;
    }

    void Start()
    {
        currentHealth = maxHealth;
        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);



        currentTarget = null;
    }
    public void SetData(EnemySpawnInfo data)
    {
        if (data == null) return;

        enemyData = data;
        maxHealth = data.maxHealth;
        currentHealth = maxHealth;
        moveSpeed = data.moveSpeed;
        attackRange = data.attackRange;
        damage = data.damage;

        healthBar?.SetMaxHealth(maxHealth);
        healthBar?.SetHealth(currentHealth);
    }


    void Update()
    {
        Transform nearestSoldier = FindNearestSoldier();

        if (nearestSoldier != null)
        {
            float zDistance = Mathf.Abs(transform.position.z - nearestSoldier.position.z);

            if (zDistance <= attackRange && !isAttacking)
            {
                StartCoroutine(DealDamageRoutine(nearestSoldier.GetComponent<Soldier>()));
                isAttacking = true;
            }
        }
    }




    public void SetTarget(GameObject target)
    {
        defaultTarget = target.transform;
        mover.SetTarget(defaultTarget);
    }

    Transform FindNearestSoldier()
    {
        float closestDist = detectionRadius;
        Transform closest = null;

        foreach (var soldier in SoldierManager.Instance.GetAllSoldiers())
        {
            if(soldier == null) continue;
            float dist = Vector3.Distance(transform.position, soldier.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = soldier.transform;
            }
        }

        return closest;
    }

    bool IsTargetValid(Transform t)
    {
        return t != null && Vector3.Distance(transform.position, t.position) <= detectionRadius;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        healthBar?.SetHealth(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Soldier") || other.CompareTag("Player"))
        {
            StartCoroutine(DealDamageRoutine(other.GetComponent<Soldier>()));
        }
    }

    private IEnumerator DealDamageRoutine(Soldier soldier)
    {
        while (soldier != null)
        {
            soldier.TakeDamage(damage);
            yield return new WaitForSeconds(1f);
        }
        isAttacking = false;
    }
}
