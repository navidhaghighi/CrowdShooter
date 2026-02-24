using UnityEngine;
using DG.Tweening;

public class UIPanelPopScale : MonoBehaviour
{
    [Header("Animation Settings")]
    public float duration = 0.3f;
    public float startScale = 0f;
    public float endScale = 1f;
    public Ease easeType = Ease.OutBack;

    private void OnEnable()
    {
        // Reset to start scale before animating
        transform.localScale = Vector3.one * startScale;

        // Animate to end scale
        transform.DOScale(endScale, duration).SetEase(easeType);
    }

    private void OnDisable()
    {
        // Optional: reset scale when disabled
        transform.localScale = Vector3.one * startScale;
    }
}