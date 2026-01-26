using UnityEngine;

public class ScreenFlashOnEnemyEffect : MonoBehaviour, IEnemyEffectReaction
{
    [Header("Effect Flash Colors")]
    public Color slowdownColor = Color.yellow;
    public Color freezeColor = Color.cyan;
    public Color shieldColor = Color.green;
    public Color defaultColor = Color.white;

    public void OnEffectActivated(InlineGateEffect effect)
    {
        Color flashColor = GetColorForEffect(effect);

        // 🔴 Start continuous flash until explicitly stopped
        ScreenFlash.Instance.StartContinuousFlash(flashColor, 1, 1);
    }

    public void OnEffectExpired(InlineGateEffect effect)
    {
        // 🟢 Stop continuous flash when effect expires
        ScreenFlash.Instance.StopFlash();

        // Optional: do a final one-shot flash to emphasize expiration
        // ScreenFlash.Instance.StartFlashOnce(GetColorForEffect(effect), 0.1f, 0.1f, 1, 0.3f);
    }

    private Color GetColorForEffect(InlineGateEffect effect)
    {
        if (effect is SlowdownEffect) return slowdownColor;
        if (effect is ShieldEffect) return shieldColor;

        return defaultColor;
    }
}