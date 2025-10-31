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

    public static ITargetable ResolveFrontmostTarget(float shooterX)
    {
        var sortedTargets = activeTargets
            .OrderBy(t => t.Position.z);

        foreach (var target in sortedTargets)
        {
            UnityEngine.Debug.Log($"this is target width{target.Width} this is target name {target.GetName()} this is shooter x {shooterX} and this is target x {target.Position.x} Target at Z: {target.Position.z}, IsActive: {target.IsActiveTarget}, IsXAligned: {target.IsXAligned(shooterX)}");       
        }

        return activeTargets
            .Where(t => t != null && t.IsActiveTarget && t.IsXAligned(shooterX))
            .OrderBy(t => t.Position.z)
            .FirstOrDefault();
    }

}
