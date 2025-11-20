using UnityEngine;
using UnityEngine.UI;

public class FlashOverlayDeathReaction : MonoBehaviour, IDeathReaction
{
    [Header("Flash Overlay")]
    public Image flashOverlay;
    private float flashAlpha = 0f;

    public void OnDeath()
    {
        flashAlpha = 0.5f; // brief red flash
        if (flashOverlay)
            flashOverlay.color = new Color(1f, 0f, 0f, flashAlpha);
    }

    void Update()
    {
        if (flashOverlay && flashAlpha > 0f)
        {
            flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, Time.deltaTime * 2f);
            flashOverlay.color = new Color(1f, 0f, 0f, flashAlpha);
        }
    }
}
