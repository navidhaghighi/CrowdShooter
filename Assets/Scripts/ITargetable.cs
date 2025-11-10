using UnityEngine;

public interface ITargetable
{
    Vector3 Position { get; }
    float Width { get; }
    bool IsActiveTarget { get; } // ✅ New: should this be considered for targeting?
    void TakeDamage(int amount);

    bool IsXAligned(float x)
    {
        float halfWidth = Width * 0.5f;
        return x >= (Position.x - halfWidth) && x <= (Position.x + halfWidth);
    }

    // NEW: Optional override for shooter-based filtering
    bool CanBeTargetedBy(float shooterZ);

    string GetName();
}
