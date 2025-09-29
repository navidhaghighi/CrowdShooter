using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public float moveSpeed = 3f;
    public Transform target; // Usually the player or crowd root
    public GameObject deathEffect; // Optional: particle prefab

    void Start()
    {
        currentHealth = maxHealth;
        if (target == null)
        {
            target = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
    }

    void Update()
    {
        //moving logic moved to approachplayer script
        /*if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
        }*/
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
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
        if (other.CompareTag("Soldier")||other.CompareTag("Player"))
        {
            // Optional: damage soldier or trigger combat
            Destroy(other.gameObject); // Simple logic: kill soldier on contact
        }
    }
}
