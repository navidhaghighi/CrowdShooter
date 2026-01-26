using UnityEngine;

public interface ITargetable
{
    Vector3 Position { get; }
    float Width { get; }
    bool IsActiveTarget { get; }

    int CurrentHealth { get; } 

    void TakeDamage(int amount, Vector3 hitPoint, Vector3 hitNormal);

    void Die();
}