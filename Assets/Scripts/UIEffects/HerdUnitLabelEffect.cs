using UnityEngine;
using TMPro;
using DG.Tweening; // requires DOTween

public class HerdUnitLabelEffect : MonoBehaviour, IHerdReaction
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private float tweenDuration = 0.5f;
    [SerializeField] private Color loseColor = Color.red;
    [SerializeField] private Color normalColor = Color.white;

    private int displayedCount = 0;
    private Tween numberTween;
    private Tween colorTween;
    private Vector3 originalScale;

    void Awake()
    {
        if (label != null)
            originalScale = label.transform.localScale;
    }

    public void OnHerdCountChanged(int newCount, bool gained)
    {
        AnimateCountChange(newCount, gained);
    }

    private void AnimateCountChange(int targetCount, bool gained)
    {
        numberTween?.Kill();

        int startCount = displayedCount;
        numberTween = DOTween.To(
            () => startCount,
            x => {
                displayedCount = x;
                if (label != null) label.text = displayedCount.ToString();
            },
            targetCount,
            tweenDuration
        ).SetEase(Ease.OutQuad);

        // Bounce scale safely
        if (label != null)
        {
            label.transform.localScale = originalScale;
            label.transform.DOScale(originalScale * 1.2f, 0.15f)
                 .SetLoops(2, LoopType.Yoyo);
        }

        // Flash red if losing
        if (!gained && label != null)
        {
            colorTween?.Kill();
            label.color = loseColor;
            colorTween = label.DOColor(normalColor, 0.5f);
        }
    }

}
