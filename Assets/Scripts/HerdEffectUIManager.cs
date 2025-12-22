using UnityEngine;
using System.Collections.Generic;

public class HerdEffectUIManager : MonoBehaviour
{
    [SerializeField] private EffectCircleUI circleUIPrefab;
    [SerializeField] private EffectDurationUI durationUIPrefab; // 👈 new prefab for duration bar
    [SerializeField] private Transform uiContainer;

    private readonly Dictionary<IHerdEffect, EffectCircleUI> circleMap = new();
    private readonly Dictionary<IHerdEffect, EffectDurationUI> durationMap = new();

    public void ShowEffect(IHerdEffect effect)
    {
        // Charge‑up circle
        var circle = Instantiate(circleUIPrefab, uiContainer);
        circle.Initialize(effect.EffectName, effect.EffectColor);
        circleMap[effect] = circle;

        // Duration bar (hidden until activated)
        var bar = Instantiate(durationUIPrefab, uiContainer);
        bar.Initialize(effect.EffectName, effect.EffectColor);
        bar.gameObject.SetActive(false);
        durationMap[effect] = bar;
    }


    public void UpdateEffects(List<IHerdEffect> activeEffects)
    {
        foreach (var effect in activeEffects)
        {
            // Update circle fill based on damage progress
            if (circleMap.TryGetValue(effect, out var circle))
            {
                float fraction = effect.AccumulatedDamage / effect.Threshold;
                circle.SetChargeFraction(fraction);
            }

            // Update duration bar if activated
            if (durationMap.TryGetValue(effect, out var bar))
            {
                if (effect.Activated)
                {
                    bar.gameObject.SetActive(true);
                    bar.SetRemaining(effect.Remaining, effect.Duration);
                }
            }
        }
    }

    public void RemoveEffect(IHerdEffect effect)
    {
        if (circleMap.TryGetValue(effect, out var circle))
        {
            circle.FadeOutAndDestroy();
            circleMap.Remove(effect);
        }
        if (durationMap.TryGetValue(effect, out var bar))
        {
            bar.FadeOutAndDestroy();
            durationMap.Remove(effect);
        }
    }
}