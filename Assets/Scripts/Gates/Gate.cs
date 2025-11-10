using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Gate : MonoBehaviour, ITargetable
{

    [SerializeField] private MonoBehaviour[] valueReactionSources;
    private IGateValueReaction[] valueReactions;

    [Tooltip("Sources for when a hero collides with the gate")]
    [SerializeField] private MonoBehaviour[] unitHitReactionSources;
    private IGateHitUnitReaction[] unitHitReactions;

    protected int requiredHits;
    [SerializeField] protected MonoBehaviour[] hitReactionSources;
    protected IGateHitReaction[] hitReactions;

    public bool isPassedHero = false;
    public float heroZThreshold = 0f; // Set this when gate is spawned

    private float lastDamageTime = -999f;
    private const float damageCooldown = 0.1f;


    public bool IsActiveTarget => gameObject.activeSelf;

    public bool CanBeTargetedBy(float shooterZ)
    {
        // Allow targeting if shooter is behind the gate
        return IsActiveTarget && (!isPassedHero || shooterZ < transform.position.z);
    }

    public GameObject gateQuad; // assign your quad GameObject in Inspector

    public virtual float Width => gateQuad != null ? gateQuad.transform.localScale.x : 1f;

    public Vector3 Position => transform.position;

    protected GateEffectInfo gateInfo;
    [HideInInspector]
    public UnityEvent<GateActivationPayload> onGateActivated = new UnityEvent<GateActivationPayload>();

    public TextMeshPro hitCounterText;
    [SerializeField] private float triggerDistance = 0.5f;

    private CombatUnitManager unitManager => CombatUnitManager.Instance;
    Action<GateActivationPayload> onGateDestroyed;

    private Vector3 defaultTextScale;

    public virtual void Initialize(GateEffectInfo info, GunDatabase gunDatabase, Action<GateActivationPayload> onGateDestroyed,GateMover mover)
    {
        this.onGateDestroyed = onGateDestroyed;
        gateInfo = info;
        if (hitCounterText != null)
            defaultTextScale = hitCounterText.transform.localScale;
    }

    protected virtual void Start()
    {
        unitHitReactions = Array.ConvertAll(unitHitReactionSources, x => x as IGateHitUnitReaction);
        valueReactions = Array.ConvertAll(valueReactionSources, x => x as IGateValueReaction);
        hitReactions = Array.ConvertAll(hitReactionSources, x => x as IGateHitReaction);
    }


    void Update()
    {
        foreach (var unit in unitManager.GetAllUnits().ToList())
        {
            if (unit == null) continue;
            if (!IsTouchingGate(unit)) continue;

            if (unit is Hero hero)
            {
                OnHeroTouch(hero);
            }
            else if (unit is Soldier soldier)
            {
                OnSoldierTouch(soldier);
            }
        }

    }



    protected virtual void OnDamage(int damage)
    {

        foreach (var item in hitReactions)
            item.OnGateHit(this);
        foreach (var item in valueReactions)
            item.OnGateValueChanged(requiredHits);
        SetCounterText(requiredHits.ToString());

    }

    protected virtual void OnHeroTouch(Hero hero)
    {
        gameObject.SetActive(false);
        foreach (var item in unitHitReactions)
            item.OnGateHitUnit(hero,requiredHits);
    }

    protected virtual void OnSoldierTouch(Soldier soldier)
    {
        gameObject.SetActive(false);
        foreach (var item in unitHitReactions)
            item.OnGateHitUnit(soldier, requiredHits);
    }

    public void DestroyGate()
    {
        var payload = new GateActivationPayload(gateInfo, 0);
        payload.gateObject = this;
        payload.position = transform.position;
        onGateDestroyed?.Invoke(payload);
    }

    public string GetName()
    {
        return gameObject.name;
    }

    public void TakeDamage(int amount)
    {
        if (gameObject == null || !gameObject.activeSelf)
            return;

        if (Time.time - lastDamageTime < damageCooldown)
            return;

        lastDamageTime = Time.time;
        OnDamage(amount);
    }


    public void SetCounterText(string text)
    {
        if (hitCounterText != null)
            hitCounterText.text = text;
    }

    bool IsTouchingGate(CombatUnit unit)
    {
        float gateHalfWidth = Width * 0.5f;
        float unitHalfWidth = unit.Width * 0.5f;

        float xDistance = Mathf.Abs(unit.transform.position.x - Position.x);
        float zDistance = Mathf.Abs(unit.transform.position.z - Position.z);

        bool xOverlap = xDistance <= (gateHalfWidth + unitHalfWidth);
        bool zCloseEnough = zDistance <= triggerDistance;

        return xOverlap && zCloseEnough;
    }
}

[System.Serializable]
public class GateActivationPayload
{
    public Gate gateObject;
    public GateEffectInfo gateInfo;
    public int soldierDelta; // +N or -N
    public Soldier touchedSoldier; // optional
    public Hero touchedHero; // optional
    public bool wasShot; // optional flag for damage-based activation
    public GunController.GunType newGunType; // optional for gun change gates
    public Vector3 position; // optional position info

    public GateActivationPayload(GateEffectInfo info, int delta)
    {
        gateInfo = info;
        soldierDelta = delta;
    }
}

