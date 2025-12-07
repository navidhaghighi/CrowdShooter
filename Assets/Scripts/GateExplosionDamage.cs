using UnityEngine;

public class GateExplosionDamage : MonoBehaviour, IGateExplosionReaction
{
    [SerializeField] private Transform explosionCenter;
    [SerializeField] private int damageAmount = 50;

    public void OnGateExplode(Vector3 position, float radius)
    {
        var allUnits = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey).GetAllSoldiers();

        foreach (var unit in allUnits)
        {
            if (unit == null || unit.Dead) continue;

            float distance = Vector3.Distance(explosionCenter.position, unit.transform.position);
            if (distance <= radius)
            {
                unit.TakeDamage(damageAmount);
            }
        }
    }
}
