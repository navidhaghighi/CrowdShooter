using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static TargetingSystem2D;

public class SoldierHerdController : MonoBehaviour, IBankedSoldiersChangedReaction
{

    public SoldierState CurrentState { get; private set; } = SoldierState.Idle;
    public Transform defaultPosition;
    public bool ShootBackward { get; set; } = false;
    public GunDatabase gunDatabase;
    [SerializeField] private SpacingConfig spacingConfig;
    [SerializeField] private MonoBehaviour[] spawnReactionSources;
    private IUnitSpawnReaction[] spawnReactions;

    [SerializeField] private MonoBehaviour[] gateChangeSoldiersReactionSources;
    private IOnGateChangedSoldiers[] gateChangedSoldiersReactions;
    [SerializeField] private MonoBehaviour[] herdReactionSources;
    private IHerdReaction[] herdReactions;

    public float moveSpeed = 1f;
    private List<Soldier> soldiers = new();

    [SerializeField] private SoldierBank soldierBank;
    [SerializeField] private MonoBehaviour[] soldierCountReactionSources;
    private ISoldierCountChangedReaction[] soldierCountReactions;

    /// <summary>
    /// Controls whether herd auto-repositions after soldiers are removed.
    /// </summary>
    public bool AutoRepositionOnRemoval { get; set; } = true;


    void Awake()
    {
        soldierCountReactions = Array.ConvertAll(soldierCountReactionSources, x => x as ISoldierCountChangedReaction);
        herdReactions = Array.ConvertAll(herdReactionSources, x => x as IHerdReaction);
        spawnReactions = Array.ConvertAll(spawnReactionSources, x => x as IUnitSpawnReaction);
        gateChangedSoldiersReactions = Array.ConvertAll(gateChangeSoldiersReactionSources, x => x as IOnGateChangedSoldiers);
    }

    private void Start()
    {
        lastBankedCount = soldierBank.TotalSoldiers;
    }

    private int lastBankedCount = 1;


    public void OnSoldierShoot(Vector3 position, Vector3 direction, float distance)
    {
        foreach (var soldier in soldiers)
        {
            if (soldier != null)
                soldier.Shoot(position,direction,distance);
        }
    }

    public void RotateHerd(TargetDirection direction)
    {
        Vector3 dir = (direction == TargetDirection.Forward) ? Vector3.forward : Vector3.back;
        dir.y = 0f;

        foreach (var soldier in soldiers)
        {
            if (soldier == null) continue;

            Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
            soldier.transform.rotation = lookRot;

            if (soldier.firePoint != null)
                soldier.firePoint.forward = dir;
        }

        ShootBackward = (direction == TargetDirection.Backward);
        Debug.Log($"SoldierHerdController: Rotated herd to {direction}.");
    }

    public void ResetSpawnPoint()
    {
        transform.position = defaultPosition.position;
    }


    public void OnBankedSoldiersChanged(int newTotal)
    {
        if (lastBankedCount < 0)
        {
            lastBankedCount = newTotal;
            return;
        }

        int delta = newTotal - lastBankedCount;
        if (delta > 0)
        {
            SpawnSoldiers(delta, false);
        }

        lastBankedCount = newTotal;
    }

    public void AimAllSoldiersAt(Vector3 targetPos)
    {
        foreach (var soldier in soldiers)
        {
            if (soldier == null) continue;

            // ✅ Ignore vertical difference
            Vector3 dir = targetPos - soldier.transform.position;
            dir.y = 0f; // flatten direction to XZ plane

            if (dir == Vector3.zero) continue;

            dir.Normalize();

            // Rotate only on horizontal plane
            Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
            soldier.transform.rotation = lookRot;

            if (soldier.firePoint != null)
                soldier.firePoint.forward = dir;
        }
    }

    public List<Soldier> GetAllSoldiers() => soldiers;

    public void RegisterSoldier(Soldier soldier)
    {
        soldier.OnSoldierDied += HandleSoldierDeath;

        if (!soldiers.Contains(soldier))
        {
            soldiers.Add(soldier);
            soldier.transform.SetParent(transform);
        }
    }

    public void SpawnSoldiers(int count,bool silent)
    {
        if (spacingConfig == null || count <= 0) return;

        // Spawn new soldiers at herd center
        for (int i = 0; i < count; i++)
        {
            Vector3 center = transform.position;
            GameObject obj = Instantiate(soldierBank.GetSoldierPrefab(), center, Quaternion.identity, transform);

            CombatUnit unit = obj.GetComponent<CombatUnit>();
            if (unit != null)
            {
                unit.Initialize(GunController.GunType.AK47, null, gunDatabase, null);

                if (unit is Soldier soldier)
                {
                    RegisterSoldier(soldier);

                    soldier.AddState(CurrentState);

                }


                foreach (var reaction in spawnReactions)
                    reaction?.OnUnitSpawn(unit);
            }
        }

        // Smoothly reposition herd outward
        RepositionHerdSmooth();

        NotifyCountChanged(count,silent);
    }

    public void DisableAllSoldiers()
    {
        foreach (var soldier in soldiers)
        {
            soldier.gameObject.SetActive(false);
        }
    }

    public void AddHerdState(SoldierState state)
    {
        CurrentState |= state;
        foreach (var soldier in soldiers)
            soldier?.AddState(state);
    }

    public void RemoveHerdState(SoldierState state)
    {
        CurrentState &= ~state;
        foreach (var soldier in soldiers)
            soldier?.RemoveState(state);
    }


    private void RepositionHerdSmooth()
    {
        if (spacingConfig == null) return;

        float spacingX = spacingConfig.unitGridSpacing;
        float spacingZ = 0.3f;

        int total = soldiers.Count;
        int peak = 1;
        while (DiamondSum(peak) < total) peak++;
        List<int> sequence = BuildDiamond(peak);

        int index = 0;
        for (int r = 0; r < sequence.Count; r++)
        {
            int rowWidth = sequence[r];
            float totalWidth = (rowWidth - 1) * spacingX;
            float startX = -totalWidth * 0.5f;

            for (int c = 0; c < rowWidth && index < soldiers.Count; c++)
            {
                float x = startX + c * spacingX;
                float z = r * spacingZ;
                Vector3 targetLocalPos = new Vector3(x, 0, -z);

                Soldier soldier = soldiers[index];
                if (soldier != null)
                    StartCoroutine(SmoothMove(soldier.transform, targetLocalPos));

                index++;
            }
        }
    }

    private IEnumerator SmoothMove(Transform soldier, Vector3 targetLocalPos)
    {
        Vector3 start = soldier.localPosition;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.4f; // 0.4s transition
            soldier.localPosition = Vector3.Lerp(start, targetLocalPos, t);
            yield return null;
        }
    }

    public void HandleSoldierDeath(CombatUnit soldier)
    {
        if (soldiers.Remove((Soldier)soldier))
        {
            foreach (var reaction in herdReactions)
                reaction.OnHerdCountChanged(soldiers.Count, false);

            NotifyCountChanged(-1,false);

            if (AutoRepositionOnRemoval)   // ✅ conditional
                RepositionHerdSmooth();
        }
    }

    public void RemoveAllSoldiers()
    {
        int removed = 0;
        for (int i = soldiers.Count - 1; i >= 0; i--)
        {
            Soldier soldier = soldiers[i];
            soldiers.RemoveAt(i);
            soldier.Die();
            removed++;
        }
        if (removed > 0)
        {
            NotifyCountChanged(-removed, false);
        }
    }

    public void RemoveBatchSoldiers(int count)
    {
        int removed = 0;
        //sometimes the count number is negative, so we take the absolute value
        count =  Math.Abs(count);
        for (int i = soldiers.Count - 1; i >= 0 && removed < count; i--)
        {
            Soldier soldier = soldiers[i];
            soldiers.RemoveAt(i);
            soldier.Die();
            removed++;
        }

        if (removed > 0)
        {
            NotifyCountChanged(-removed,false);


            if (AutoRepositionOnRemoval)   // ✅ conditional
                RepositionHerdSmooth();
        }
    }


    private void NotifyCountChanged(int delta,bool silent)
    {
        int newCount = soldiers.Count;

        foreach (var reaction in herdReactions)
            reaction.OnHerdCountChanged(newCount, delta > 0);

        foreach (var reaction in soldierCountReactions)
            reaction?.OnSoldierCountChanged(newCount, delta,silent);
    }


    public void Slide(float movement, float dummy = 1f)
    {
        Vector3 pos = transform.position;
        pos.x += movement;
        transform.position = pos;
    }

    public void MoveForward(float deltaTime)
    {
        Vector3 pos = transform.position;
        pos.z += moveSpeed * deltaTime;
        transform.position = pos;
    }
    public void StrafeAll(float direction)
    {
        foreach (var soldier in soldiers)
            soldier?.StartStrafe(direction);
    }

    public void StopStrafeAll()
    {
        foreach (var soldier in soldiers)
            soldier?.StopStrafe();
    }

    public void OnLevelWon()
    {
        foreach (var item in soldiers)
        {
            item.OnGameWon();
        }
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

    public void OnSoldiersInitialized(int initialCount)
    {
    }

    public int SoldierCount => soldiers.Count;
}