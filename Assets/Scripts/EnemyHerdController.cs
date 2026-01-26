using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class EnemyHerdController : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] herdReactionSources;
    private IHerdReaction[] herdReactions;


    public List<EnemyController> enemies = new();
    private Transform playerTarget;
    private System.Action<EnemyController> onEnemyDied;
    //cached
    private float defaultSpeed;
    public float moveSpeed = 5f;
    public float bombTriggerDistance = 1f;

    public TextMeshProUGUI herdLabel;
    public InlineEnemySpawn SpawnInfo;

    private readonly List<IHerdEffect> activeEffects = new();


    private void Awake()
    {
        defaultSpeed = moveSpeed;
        herdReactions = System.Array.ConvertAll(herdReactionSources, x => x as IHerdReaction);
    }

    public void Initialize(Transform target, System.Action<EnemyController> deathCallback)
    {
        playerTarget = target;
        onEnemyDied = deathCallback;
    }

    public void MoveForward(float deltaTime)
    {
        // Use this herd's local effects, not the global manager
        float speedMult = GetEffectiveSpeedMultiplier(deltaTime);
        float effectiveSpeed = moveSpeed * speedMult;

        Vector3 pos = transform.position;
        float newZ = pos.z - effectiveSpeed * deltaTime;
        transform.position = new Vector3(pos.x, pos.y, newZ);
    }

    public void UpdateMovement(float deltaTime)
    {
        var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.GetAllSoldiers();
        if (units == null || !units.Any())
        {
            MoveForward(deltaTime);
            return;
        }

        MoveForward(deltaTime);

        foreach (var enemy in enemies.ToList())
        {
            if (enemy == null) continue;

            float zDist = Mathf.Abs(enemy.transform.position.z - units.First().transform.position.z);

            if (zDist <= bombTriggerDistance)
            {
                enemy.transform.SetParent(null);

                var target = units[Random.Range(0, units.Count)].transform;
                if(enemy.suicideRunActive) continue;
                enemy.BeginSuicideRun(target);

            }
        }

        UpdateLabel();
    }


    private float GetEffectiveSpeedMultiplier(float deltaTime)
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            activeEffects[i].Update(deltaTime);
            if (activeEffects[i].IsExpired)
                activeEffects.RemoveAt(i);
        }

        // Combine multipliers (e.g. multiple slows)
        return activeEffects.Aggregate(1f, (mult, e) => mult * e.GetSpeedMultiplier());
    }
    public void SpawnDiamondFormation(InlineEnemySpawn spawnInfo)
    {
        SpawnInfo = spawnInfo;
        int target = spawnInfo.count;
        float rowSpacingZ = (spawnInfo.spacing.z > 0) ? spawnInfo.spacing.z : 1f;

        int peak = 1;
        while (DiamondSum(peak) < target) peak++;

        List<int> sequence = BuildDiamond(peak);
        int sum = Sum(sequence);

        int surplus = sum - target;
        if (surplus > 0)
        {
            PruneSymmetricPairs(sequence, surplus);
            sum = Sum(sequence);
        }

        int deficit = target - sum;
        if (deficit > 0)
        {
            int mid = sequence.Count / 2;
            sequence[mid] += deficit;
            sum = Sum(sequence);
        }


        int spawned = 0;
        for (int r = 0; r < sequence.Count && spawned < target; r++)
        {
            int rowWidth = sequence[r];
            float totalWidth = (rowWidth - 1) * spawnInfo.spacing.x;
            float startX = -totalWidth * 0.5f;

            for (int c = 0; c < rowWidth && spawned < target; c++)
            {
                float x = startX + c * spawnInfo.spacing.x;
                float z = r * rowSpacingZ;

                Vector3 pos = transform.position + new Vector3(x, 0, z);


                var enemy = EnemyPool.Instance.GetEnemy(spawnInfo.prefab, new Vector3(x, 0, z), transform);
                enemy.Initialize(onEnemyDied);
                enemy.OwningHerd = this;
                enemies.Add(enemy);
                TargetingSystem2D.RegisterTarget(enemy);
                DistanceCullingManager.Instance.RegisterEnemy(enemy);

                spawned++;
            }
        }


        // ✅ Notify reactions once with new total
        foreach (var reaction in herdReactions)
            reaction.OnHerdCountChanged(enemies.Count, gained: true);

        UpdateLabel();

    }

    private int DiamondSum(int peak)
    {
        int asc = peak * (peak + 1) / 2;
        int desc = (peak - 1) * peak / 2;
        return asc + desc;
    }

    private List<int> BuildDiamond(int peak)
    {
        var seq = new List<int>(peak * 2 - 1);
        for (int w = 1; w <= peak; w++) seq.Add(w);
        for (int w = peak - 1; w >= 1; w--) seq.Add(w);
        return seq;
    }

    private int Sum(List<int> list)
    {
        int s = 0; for (int i = 0; i < list.Count; i++) s += list[i]; return s;
    }

    private void PruneSymmetricPairs(List<int> seq, int surplus)
    {
        int n = seq.Count;
        int mid = n / 2;

        var candidates = new List<(int width, int leftIdx, int rightIdx)>();
        for (int i = 0; i < mid; i++)
        {
            int leftWidth = seq[i];
            int rightIdx = n - 1 - i;
            int rightWidth = seq[rightIdx];

            if (i == 0) continue;
            if (i == mid) continue;
            if (leftWidth != rightWidth) continue;

            candidates.Add((leftWidth, i, rightIdx));
        }

        candidates.Sort((a, b) => a.width.CompareTo(b.width));

        foreach (var c in candidates)
        {
            int pairCost = c.width * 2;
            if (pairCost <= surplus)
            {
                seq[c.leftIdx] = 0;
                seq[c.rightIdx] = 0;
                surplus -= pairCost;
            }
            if (surplus <= 0) break;
        }

        seq.RemoveAll(w => w == 0);
    }

    public bool Contains(EnemyController enemy) => enemies.Contains(enemy);

    public void RemoveEnemy(EnemyController enemy)
    {
        enemies.Remove(enemy);

        // ✅ Notify reactions once with new total
        foreach (var reaction in herdReactions)
            reaction.OnHerdCountChanged(enemies.Count, gained: false);
        // ✅ Unregister from CullingManager
        DistanceCullingManager.Instance.UnregisterEnemy(enemy);
        EnemyPool.Instance.ReturnEnemy(SpawnInfo.prefab, enemy);

        UpdateLabel();
    }

    public bool IsEmpty() => enemies.Count == 0;

    public void UpdateLabel()
    {
        if (herdLabel != null)
            herdLabel.text = enemies.Count.ToString();
    }

    // ✅ New methods to inform enemies of status effects
    public void ApplyEffectToAll(IHerdEffect effect)
    {
        activeEffects.Add(effect);
        foreach (var enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead())
                enemy.ApplyStatusEffect(GunEffectUtility.ParseEffectType(effect.EffectName));
        }
    }

    public void RemoveEffectFromAll(GunEffectType effect)
    {
        activeEffects.RemoveAll(e => e.EffectName == GunEffectUtility.EffectTypeToString(effect));
        foreach (var enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead())
                enemy.RemoveStatusEffect(effect);
        }
    }

    /// <summary>
    /// Sets the herd's movement speed directly.
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }

    public void ResetSpeed()
    {
        moveSpeed = defaultSpeed;
    }


}
