using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class AddLimitedSoldierGate : Gate
{
    public override bool IsActiveTarget => isGateActive;
    private bool isGateActive=true;
    [SerializeField] private MonoBehaviour[] bombReactionSources;
    private IBombReaction[] bombReactions;

    [SerializeField] private MonoBehaviour[] explosionReactionSources;
    private IGateExplosionReaction[] explosionReactions;

    private float cachedWidth = 1f;
    public override float Width => cachedWidth;


    [Header("Wagon & Movement")]
    public GameObject wagonRoot;
    public MeshRenderer wagonRenderer; // assign in prefab
    public Transform wagonTransform; // assign in prefab
    public WheelSpin[] wagonWheels;
    public Animator enemyAnimator;   // pushing enemy
    public Transform targetPoint;    // where wagon should arrive
    public float moveSpeed = 2f;

    [Header("Explosion Settings")]
    public float countdownDuration = 3f;
    public float explosionRadius = 10f; // in world units

    private float countdownTimer = 0f;
    private bool isCountingDown = false;
    private bool wagonMoving = false;


   protected override void Start()
    {
        base.Start();
        bombReactions = Array.ConvertAll(bombReactionSources, x => x as IBombReaction);

        explosionReactions = Array.ConvertAll(explosionReactionSources, x => x as IGateExplosionReaction);

        if (wagonRenderer != null)
            cachedWidth = wagonRenderer.bounds.size.x;
    }



    void Update()
    {
        if (isCountingDown )
        {
            countdownTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(countdownTimer / countdownDuration);

            if (progress >= 1f)
                isCountingDown = false;
        }
    }


    public override void ActivateGate()
    {
        base.ActivateGate();
        DestroyGate();
    }
    
    protected override void OnDamage(int amount)
    {
        requiredHits -= amount;
        base.OnDamage(amount);

        if (requiredHits <= 0)
        {
            ActivateGate();

            return;
        }
    }



    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, GateMover mover)
    {

        base.Initialize(info, gunDatabase, mover);
        AddLimitedSoldiersInfo limitedGateInfo = info as AddLimitedSoldiersInfo;
        requiredHits = limitedGateInfo.shotsRequired;
        gatePayload.soldierDelta = limitedGateInfo.rewardCount;
        if (mover != null)
        {
            mover.onStartMoving.AddListener(OnStartMoving);
            mover.onReachedTarget.AddListener(OnReachedTarget);
            mover.StopWhenReachingHero();
        }
    }

    void OnStartMoving()
    {
        enemyAnimator?.SetBool("Push", true);
    }

    void OnReachedTarget()
    {
        if (isGateActive==false)
            return;
        enemyAnimator?.SetBool("Push", false);
        enemyAnimator.SetTrigger("Action");

        foreach (var item in wagonWheels)
            item.enabled = false;

        StartCountdownVisual();
        StartCoroutine(CountdownRoutine());   // <-- start ticking updates
        TriggerGateAction();                  // still handles final explosion
    }

    void StartCountdownVisual()
    {
        foreach (var reaction in bombReactions)
            reaction?.OnCountdownStart(countdownDuration, explosionRadius);
    }

    private IEnumerator CountdownRoutine()
    {
        isCountingDown = true;
        countdownTimer = 0f;

        while (isCountingDown)
        {
            // Wait one second between updates
            yield return new WaitForSeconds(1f);

            countdownTimer += 1f;
            float progress = Mathf.Clamp01(countdownTimer / countdownDuration);

            foreach (var reaction in bombReactions)
                reaction?.OnCountdownUpdate(progress);

            if (progress >= 1f)
                isCountingDown = false;
        }
    }


    private void TriggerGateAction()
    {
        StartCoroutine(DelayedExplosion());
    }

    private IEnumerator DelayedExplosion()
    {
        yield return new WaitForSeconds(countdownDuration);
        DestroyGate();
    }

    public override void DestroyGate()
    {
        isGateActive = false;
        base.DestroyGate();

        DamageNearbyUnits(); 
        enemyAnimator.gameObject.SetActive(false);
        foreach (var reaction in explosionReactions)
            reaction?.OnGateExplode(transform.position, explosionRadius);

        foreach (var reaction in bombReactions)
            reaction?.OnExplode(gameObject);
        wagonRenderer.gameObject.SetActive(false);
        wagonRoot.SetActive(false);
        StartCoroutine(DisableEnemyRoutine());
    }

    private IEnumerator DisableEnemyRoutine()
    {
        yield return new WaitForSeconds(2f);
        enemyAnimator. gameObject.SetActive(false);
        gameObject.SetActive(false);
    }


    public Transform explosionCenter; // usually the wagon or bomb

    public void DamageNearbyUnits()
    {
        var allUnits = CombatUnitManager.Instance.GetAllUnits();

        foreach (var unit in allUnits)
        {
            float distance = Vector3.Distance(explosionCenter.position, unit.transform.position);
            if (distance <= explosionRadius)
            {
                // Apply damage or trigger death
                unit.TakeDamage(50); // or whatever logic you use
            }
        }
    }
}
