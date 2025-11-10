using UnityEngine;
using UnityEngine.UI;

public class RadialFillBombReaction : MonoBehaviour, IBombReaction
{
    [SerializeField] private Image countdownCircle;

    private float fuseTime;
    private float countdownTimer;
    private bool isCountingDown;

    public void OnCountdownStart(float fuseTime, float explosionRadius)
    {
        this.fuseTime = fuseTime;
        countdownTimer = 0f;
        isCountingDown = true;

        if (countdownCircle == null) return;

        countdownCircle.fillAmount = 0f;
        countdownCircle.color = Color.white;

        float diameter = explosionRadius * 2f;
        countdownCircle.rectTransform.sizeDelta = new Vector2(diameter, diameter);
    }

    void Update()
    {
        if (!isCountingDown || fuseTime <= 0f) return;

        countdownTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(countdownTimer / fuseTime);
        OnCountdownUpdate(progress);
    }

    public void OnCountdownUpdate(float progress)
    {
        if (countdownCircle == null) return;

        countdownCircle.fillAmount = progress;
        countdownCircle.color = Color.Lerp(Color.white, Color.red, progress);

        if (progress >= 1f)
            isCountingDown = false;
    }

    public void OnExplode(GameObject bomb)
    {
        if (countdownCircle != null)
            countdownCircle.enabled = false;
    }
}
