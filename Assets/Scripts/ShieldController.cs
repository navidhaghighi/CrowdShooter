using DG.Tweening;
using System.Collections;
using System.Linq;
using UnityEngine;

public class ShieldController : MonoBehaviour
{
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private SoldierHerdController herd;

    // ✅ Drag your particle prefab (cyan burst / pushback FX) here in Inspector
    [SerializeField] private GameObject shieldImpactPrefab;

    private bool isActive;
    private Coroutine shieldRoutine;

    public void ActivateShield(float duration)
    {
        if (isActive && shieldRoutine != null)
            StopCoroutine(shieldRoutine);

        isActive = true;

        // Calculate herd bounds to determine radius and center
        Vector3 herdCenter;
        float radius;
        CalculateHerdBounds(out herdCenter, out radius);

        // Place shield at herd’s X/Z center, but force Y = 0
        shieldVisual.transform.position = new Vector3(herdCenter.x, 0f, herdCenter.z);
        shieldVisual.SetActive(true);

        // Animate scale to diameter (radius * 2)
        shieldVisual.transform.localScale = Vector3.zero;
        shieldVisual.transform.DOScale(Vector3.one * (radius * 2f), 0.3f).SetEase(Ease.OutBack);

        foreach (var soldier in herd.GetAllSoldiers())
            soldier.AddState(SoldierState.Shielded);

        shieldRoutine = StartCoroutine(ShieldTimer(duration));
    }

    private void CalculateHerdBounds(out Vector3 center, out float radius)
    {
        var soldiers = herd.GetAllSoldiers();
        if (soldiers == null || soldiers.Count == 0)
        {
            center = transform.position;
            radius = 1f;
            return;
        }

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;

        foreach (var s in soldiers)
        {
            Vector3 pos = s.transform.position;
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.z < minZ) minZ = pos.z;
            if (pos.z > maxZ) maxZ = pos.z;
        }

        center = new Vector3((minX + maxX) * 0.5f, 0f, (minZ + maxZ) * 0.5f); // force Y=0
        radius = Mathf.Max(maxX - minX, maxZ - minZ) * 0.5f + 1f; // add padding
    }

    private IEnumerator ShieldTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        DeactivateShield();
    }

    public void DeactivateShield()
    {
        if (!isActive) return;
        isActive = false;

        foreach (var soldier in herd.GetAllSoldiers())
            soldier.RemoveState(SoldierState.Shielded);

        shieldVisual.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack)
            .OnComplete(() => shieldVisual.SetActive(false));
    }

    private void Update()
    {
        if (!isActive) return;

        float radius = shieldVisual.transform.localScale.x * 0.5f;
        Vector3 center = shieldVisual.transform.position;
        float sqrRadius = radius * radius;

        var targets = TargetingSystem2D.GetActiveTargets();
        foreach (var target in targets.ToList())
        {
            if (target == null || !target.IsActiveTarget) continue;
            if (target is InlineGateEffect) continue;

            float sqrDist = (target.Position - center).sqrMagnitude;
            if (sqrDist <= sqrRadius)
            {
                // Kill enemy
                target.Die();

                // ✅ Spawn particle FX at enemy position
                if (shieldImpactPrefab != null)
                {
                    Instantiate(shieldImpactPrefab, target.Position, Quaternion.identity);
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!isActive || shieldVisual == null) return;

        Vector3 center = shieldVisual.transform.position;
        float radius = shieldVisual.transform.localScale.x * 0.5f;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center, radius);
    }
}