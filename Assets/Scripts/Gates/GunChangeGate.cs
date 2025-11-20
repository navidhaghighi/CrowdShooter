using System;
using UnityEngine;

public class GunChangeGate : Gate
{
    [Header("Cylinder stages (largest first, smallest last)")]
    [SerializeField] private GameObject[] cylinderStages;

    [SerializeField] private MonoBehaviour gunArrivalNotifierSource;
    private IGunArrivalNotifier gunArrivalNotifier;

    [SerializeField] private MonoBehaviour[] gunChangeReactionSources;
    private IGunChangeReaction[] gunChangeReactions;

    private GunController.GunType newGunType;
    private int maxHits;
    private int currentStageIndex;

    // Width now reflects the active stage renderer
    public override float Width
    {
        get
        {
            if (cylinderStages != null && currentStageIndex >= 0 && currentStageIndex < cylinderStages.Length)
            {
                var renderer = cylinderStages[currentStageIndex].GetComponent<Renderer>();
                if (renderer != null)
                    return renderer.bounds.size.x; // or .z depending on axis
            }
            return 3f; // fallback
        }
    }

    protected override void Start()
    {
        base.Start();
        gunArrivalNotifier = gunArrivalNotifierSource as IGunArrivalNotifier;


        // Ensure only first stage is active
        for (int i = 0; i < cylinderStages.Length; i++)
            cylinderStages[i].SetActive(i == 0);

        currentStageIndex = 0;
    }

    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, GateMover mover)
    {
        base.Initialize(info, gunDatabase, mover);

        // Clone the ScriptableObject so we don't modify the asset
        ChangeGunInfo gunChangeInfo = ScriptableObject.Instantiate(info as ChangeGunInfo);

        newGunType = gunChangeInfo.newGunType;
        requiredHits = gunChangeInfo.requiredHits;
        maxHits = requiredHits;

        // Store the clone in payload
        gatePayload.gateInfo = gunChangeInfo;
    }


    protected override void OnDamage(int damage)
    {
        requiredHits -= damage;
        base.OnDamage(damage);

        UpdateStage();

        if (requiredHits <= 0)
        {
            if (gunArrivalNotifier != null)
            {
                gunArrivalNotifier.RegisterOnArrival(() =>
                {
                    ActivateGate();
                });
                DestroyGate();
            }
            else
            {
                ActivateGate();
                DestroyGate();
            }
        }
    }

    private void UpdateStage()
    {
        if (maxHits <= 0 || cylinderStages.Length == 0) return;

        float segmentSize = (float)maxHits / cylinderStages.Length;
        int stageIndex = Mathf.Clamp(
            cylinderStages.Length - Mathf.FloorToInt(requiredHits / segmentSize) - 1,
            0,
            cylinderStages.Length - 1
        );

        if (stageIndex != currentStageIndex)
        {
            Debug.LogWarning("switching stages at requiredHits " + requiredHits + " and this is max hits " + maxHits);

            // Switch stages
            for (int i = 0; i < cylinderStages.Length; i++)
                cylinderStages[i].SetActive(i == stageIndex);

            currentStageIndex = stageIndex;


        }
    }

    protected override void OnSoldierTouch(Soldier soldier)
    {
        gatePayload.touchedSoldier = soldier;
        base.OnSoldierTouch(soldier);
        ActivateGate();
    }

    public override void ActivateGate()
    {
        ChangeGunInfo changeGunInfo = gatePayload.gateInfo as ChangeGunInfo;
        changeGunInfo.requiredHits = requiredHits;
        changeGunInfo.newGunType = newGunType;
        gatePayload.gateInfo = changeGunInfo;

        base.ActivateGate();
    }

    public override void DestroyGate()
    {
        // Ensure all cylinders are hidden
        foreach (var cyl in cylinderStages)
        {
            if (cyl != null)
                cyl.SetActive(false);
        }

        // Notify stage change reactions

        base.DestroyGate();
    }

}
