using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class AddLimitedSoldierGate : Gate
{

    [SerializeField] private MonoBehaviour[] bombReactionSources;
    private IBombReaction[] bombReactions;

    [SerializeField] private MonoBehaviour[] explosionReactionSources;
    private IGateExplosionReaction[] explosionReactions;

    private float cachedWidth = 1f;
    public override float Width => cachedWidth;
    [Header("Visuals & UI")]
    public TextMeshPro soldierCountText;
    public Image countdownCircle; // radial fill image
    public Transform explosionCircle; // red damage zone mesh

    [Header("Wagon & Movement")]
    public MeshRenderer wagonRenderer; // assign in prefab
    public Transform wagonTransform; // assign in prefab
    public WheelSpin[] wagonWheels;
    public Animator enemyAnimator;   // pushing enemy
    public Transform targetPoint;    // where wagon should arrive
    public float moveSpeed = 2f;

    [Header("Explosion Settings")]
    public float explosionDelay = 2f;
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
        if (isCountingDown && countdownCircle != null)
        {
            countdownTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(countdownTimer / countdownDuration);
            countdownCircle.fillAmount = progress;
            countdownCircle.color = Color.Lerp(Color.white, Color.red, progress);

            if (progress >= 1f)
                isCountingDown = false;
        }
    }

    
    protected override void OnDamage(int amount)
    {
        base.OnDamage(amount);

        if (requiredHits <= 0)
        {
            var payload = new GateActivationPayload(gateInfo,0);
            DestroyGate();
            onGateActivated.Invoke(payload);
            gameObject.SetActive(false);
            return;
        }
    }



    public override void Initialize(GateEffectInfo info, GunDatabase gunDatabase, Action<GateActivationPayload> onGateDestroyed, GateMover mover)
    {
        requiredHits = (info as AddLimitedSoldiersInfo)?.shotsRequired ?? 0;
        base.Initialize(info, gunDatabase, onGateDestroyed, mover);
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
        enemyAnimator?.SetBool("Push", false);
        enemyAnimator.SetTrigger("IgniteBomb");

        foreach (var item in wagonWheels)
            item.enabled = false;

        SetExplosionRadius(explosionRadius); // ✅ Apply visual radius
        StartCountdownVisual();
        TriggerGateAction(); // starts coroutine for explosion
    }

    void StartCountdownVisual()
    {
        foreach (var reaction in bombReactions)
            reaction?.OnCountdownStart(countdownDuration, explosionRadius);
    }


    public void SetSoldierCount(int count)
    {
        if (soldierCountText != null)
            soldierCountText.text = count.ToString();
    }

    private void TriggerGateAction()
    {
        StartCoroutine(DelayedExplosion());
    }

    private IEnumerator DelayedExplosion()
    {
        yield return new WaitForSeconds(explosionDelay);

        foreach (var reaction in explosionReactions)
            reaction?.OnGateExplode(transform.position, explosionRadius);

        DestroyGate();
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


    void SetExplosionRadius(float radius)
    {
        explosionRadius = radius;
        if (explosionCircle != null)
        {
            explosionCircle.localScale = new Vector3(radius * 2f, radius * 2f, radius * 2f);
        }
    }
}
