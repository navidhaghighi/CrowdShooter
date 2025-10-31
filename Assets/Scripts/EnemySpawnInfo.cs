using UnityEngine;

[System.Serializable]
public class EnemySpawnInfo : SpawnInfo
{
    public string enemyName;
    public int maxHealth = 3;
    public int damage = 1;
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public GameObject deathEffect;

    public float GetStrength()
    {
        Debug.Log($"Calculating strength for {enemyName}: (MaxHealth: {maxHealth}, Damage: {damage}, MoveSpeed: {moveSpeed}, Count: {count})");
        return (maxHealth * 0.5f + damage * 1.2f + moveSpeed * 10f);
    }
}
