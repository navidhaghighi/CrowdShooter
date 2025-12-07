using System.Collections.Generic;
using System.Linq;

public static class TargetingSystem2D
{
    private static List<ITargetable> activeTargets = new();

    public static void RegisterTarget(ITargetable target)
    {
        if (!activeTargets.Contains(target))
            activeTargets.Add(target);
    }

    public static void UnregisterTarget(ITargetable target)
    {
        if (activeTargets.Contains(target))
            activeTargets.Remove(target);
    }

    public enum TargetDirection
    {
        Forward,
        Backward
    }

    public static bool HasActiveTargets()

    {
        return activeTargets.Any(t => t != null && t.IsActiveTarget);
    }

    public static ITargetable ResolveTarget(float shooterX, float shooterZ, float range, TargetDirection dir)
    {
        IEnumerable<ITargetable> candidates = activeTargets.Where(t =>
            t != null &&
            t.IsActiveTarget &&
            IsXAligned(t, shooterX) &&
            CanBeTargetedBy(t, shooterZ,dir));

        if (dir == TargetDirection.Forward)
            candidates = candidates.Where(t => t.Position.z > shooterZ && (t.Position.z - shooterZ) <= range)
                                   .OrderBy(t => t.Position.z);
        else
            candidates = candidates.Where(t => t.Position.z < shooterZ && (shooterZ - t.Position.z) <= range)
                                   .OrderByDescending(t => t.Position.z);

        return candidates.FirstOrDefault();
    }

    // ✅ Helpers live here now
    private static bool IsXAligned(ITargetable target, float x)
    {
        float halfWidth = target.Width * 0.5f;
        return x >= (target.Position.x - halfWidth) && x <= (target.Position.x + halfWidth);
    }

   private static bool CanBeTargetedBy(ITargetable target, float shooterZ, TargetDirection dir)
{
    if (!target.IsActiveTarget) return false;

    if (dir == TargetDirection.Forward)
        return shooterZ < target.Position.z; // gate ahead
    else
        return shooterZ > target.Position.z; // gate behind
}
}
