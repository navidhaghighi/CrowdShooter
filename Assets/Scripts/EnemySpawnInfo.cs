using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemySpawnData", menuName = "Game/Enemy Spawn Data")]

[System.Serializable]
public class EnemySpawnInfo : SpawnInfo
{
    public string enemyName;
    public int maxHealth = 3;
    public int damage = 1;
    public float moveSpeed = 3f;
    public float attackRange = 1.5f;
    public GameObject deathEffect;
}