using System.Collections.Generic;
using System.Diagnostics;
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

    public static ITargetable ResolveFrontmostTarget(float shooterX, float shooterZ, float range)
    {
        return activeTargets
            .Where(t => t != null
                        && t.IsActiveTarget
                        && t.IsXAligned(shooterX)
                        && t.CanBeTargetedBy(shooterZ)
                        && t.Position.z > shooterZ                 // ✅ only in front
                        && (t.Position.z - shooterZ) <= range)     // ✅ within range
            .OrderBy(t => t.Position.z)
            .FirstOrDefault();
    }




}
