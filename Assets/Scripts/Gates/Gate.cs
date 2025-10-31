using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Gate : MonoBehaviour, ITargetable
{
    public bool IsActiveTarget => gameObject.activeSelf; // ✅ Only target if in front of hero
    public SpriteRenderer spriteRenderer;
    public float Width => spriteRenderer != null ? spriteRenderer.bounds.size.x : 1f;
    public Vector3 Position => transform.position;

    private IGateEffect effectHandler;
    private GateEffectInfo gateInfo;
    [HideInInspector]
    public UnityEvent<GateActivationPayload> onGateActivated = new UnityEvent<GateActivationPayload>();

    public TextMeshPro hitCounterText;
    public List<Image> coloredImages;
    [SerializeField] private float triggerDistance = 0.5f;

    private CombatUnitManager unitManager => CombatUnitManager.Instance;

    public void Initialize(GateEffectInfo info, GunDatabase gunDatabase)
    {
        gateInfo = info;
        effectHandler = GateEffectFactory.CreateHandler(info);
        effectHandler.Initialize(this, info);
    }

    void Update()
    {
        foreach (var unit in unitManager.GetAllUnits().ToList())
        {
            if (unit == null) continue;
            if (!IsTouchingGate(unit.transform.position)) continue;

            if (unit is Hero hero)
            {
                effectHandler.OnHeroTouch(hero);
            }
            else if (unit is Soldier soldier)
            {
                effectHandler.OnSoldierTouch(soldier);
            }
        }
    }


    public string GetName()
    {
        return gameObject.name;
    }

    public void TakeDamage(int amount)
    {
        effectHandler.OnDamage(amount);

        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);
        Debug.LogWarning("GateHIT");
        SoundManager.Instance.QueueSFX("gate_hit",transform.position);
        feedbackRoutine = StartCoroutine(AnimateHitFeedback());
    }


    private Coroutine feedbackRoutine;

    private IEnumerator AnimateHitFeedback()
    {
        if (hitCounterText == null) yield break;

        Transform textTransform = hitCounterText.transform;
        Vector3 originalScale = textTransform.localScale;
        Vector3 targetScale = originalScale * 1.3f;
        float duration = 0.05f;
        float t = 0f;

        // Scale up
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = t / duration;
            textTransform.localScale = Vector3.Lerp(originalScale, targetScale, lerp);
            yield return null;
        }

        // Scale down
        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = t / duration;
            textTransform.localScale = Vector3.Lerp(targetScale, originalScale, lerp);
            yield return null;
        }

        textTransform.localScale = originalScale;
    }


    public void SetCounterText(string text)
    {
        if (hitCounterText != null)
            hitCounterText.text = text;
    }

    public void SetColor(Color color)
    {
        foreach (var img in coloredImages)
            img.color = color;
    }

    bool IsTouchingGate(Vector3 soldierPos)
    {
        return Vector3.Distance(soldierPos, transform.position) <= triggerDistance;
    }
}

[System.Serializable]
public class GateActivationPayload
{
    public GateEffectInfo gateInfo;
    public int soldierDelta; // +N or -N
    public Soldier touchedSoldier; // optional
    public Hero touchedHero; // optional
    public bool wasShot; // optional flag for damage-based activation
    public GunController.GunType newGunType; // optional for gun change gates

    public GateActivationPayload(GateEffectInfo info, int delta)
    {
        gateInfo = info;
        soldierDelta = delta;
    }
}

