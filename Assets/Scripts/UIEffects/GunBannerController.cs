using RTLTMPro;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GunBannerController : MonoBehaviour, IGunChangeReaction, IAttackUpgradeReaction
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RTLTextMeshPro label;
    [SerializeField] private Image gunIcon;
    [SerializeField] private Image timerBar;
    [SerializeField] private Image glowImage;
    [SerializeField] private float fadeDuration = 0.3f;

    [Header("Extra FX Objects")]
    [SerializeField] private GameObject weaponActivated;
    [SerializeField] private GameObject weaponDisable;

    [Header("Gun Sprites")]
    [SerializeField] private Sprite defaultGunSprite;
    [SerializeField] private List<GunSpriteEntry> gunSpriteEntries;

    [Header("Database")]
    [SerializeField] private GunDatabase gunDatabase;

    [Header("Soldier Bank Reference")]
    [SerializeField] private SoldierBank soldierBank; // provides SoldierAttack and TotalSoldiers

    private Dictionary<GunController.GunType, GunSpriteEntry> gunSpriteLookup;
    private Coroutine sequence;

    // Cache last shown RAW damage (per-soldier), computed via DamageCalculator
    private int lastShownRawDamage = 0;

    [System.Serializable]
    public class GunSpriteEntry
    {
        public GunController.GunType gunType;
        public Sprite sprite;
        public float width = 100f;
        public float height = 100f;
    }

    private void Awake()
    {
        gunSpriteLookup = new Dictionary<GunController.GunType, GunSpriteEntry>();
        foreach (var entry in gunSpriteEntries)
        {
            if (!gunSpriteLookup.ContainsKey(entry.gunType))
                gunSpriteLookup.Add(entry.gunType, entry);
        }
    }

    // Computes and shows banner using the universal calculator (no manual math)
    private void ShowTemporaryGun(GunController.GunType gunType, string gunName, GunSpriteEntry entry, float duration)
    {
        // Soldier stats
        int soldierAttack = soldierBank != null ? soldierBank.SoldierAttack : 1;
        int soldierCount = LevelContext.Instance
            .GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)
            .GetAllSoldiers().Count;

        // RAW damage per soldier (current)
        int rawCurrent = DamageCalculator.CalculateDamageForAttackLevel(
            gunDatabase,
            gunType,
            soldierAttack
        );

        // RAW damage per soldier (previous cached)
        int rawPrevious = Mathf.Max(0, lastShownRawDamage);

        // TOTAL damage (army)
        int totalPrev = rawPrevious * soldierCount;
        int totalCurr = rawCurrent * soldierCount;


        // Third line: Total change (army)
        string totalText = $"TOTAL:{totalPrev} →{totalCurr}";

        label.text = $"Damage\n{totalText}";

        // Icon and sizing
        Sprite finalSprite = entry != null && entry.sprite != null ? entry.sprite : defaultGunSprite;
        gunIcon.sprite = finalSprite;
        timerBar.fillAmount = 1f;

        //if (entry != null)
          //  gunIcon.rectTransform.sizeDelta = new Vector2(entry.width, entry.height);

        // Reset FX scales
        if (weaponActivated != null) weaponActivated.transform.localScale = Vector3.one;
        if (weaponDisable != null) weaponDisable.transform.localScale = Vector3.one;

        if (sequence != null) StopCoroutine(sequence);
        sequence = StartCoroutine(FadeSequence(duration));

        // Update cache to current RAW damage
       // lastShownRawDamage = rawCurrent;
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        if (activeDuration <= 0f) return;

        GunSpriteEntry entry = gunSpriteLookup.ContainsKey(newGunType) ? gunSpriteLookup[newGunType] : null;
        ShowTemporaryGun(newGunType, newGunType.ToString(), entry, activeDuration);
    }

    // If you want the banner to reflect attack upgrades instantly,
    // recompute previous/current via the calculator using old/new levels.
    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        if (soldierBank == null || gunDatabase == null) return;

        var gunType = GunController.Instance.currentGunType;

        // RAW damage (per soldier) computed from explicit levels using the universal calculator
        int rawPrev = DamageCalculator.CalculateDamageForAttackLevel(gunDatabase, gunType, soldierBank.SoldierAttack - 1);
        int rawCurr = DamageCalculator.CalculateDamageForAttackLevel(gunDatabase, gunType, soldierBank.SoldierAttack);

        int soldierCount = soldierBank.TotalSoldiers;
        int totalPrev = rawPrev * soldierCount;
        int totalCurr = rawCurr * soldierCount;

        label.text =
            $"Attack Upgraded to L{newLevel}\n" +
            $"Damage (per soldier): {rawPrev} → {rawCurr}\n" +
            $"TOTAL: {rawPrev}x{soldierCount}={totalPrev} → {rawCurr}x{soldierCount}={totalCurr}";

        lastShownRawDamage = rawCurr;
    }

    private IEnumerator FadeSequence(float activeDuration)
    {
        float t = 0f;
        Vector3 baseScale = glowImage != null ? glowImage.transform.localScale : Vector3.one;

        // Fade in
        while (t < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;

        // Activated FX
        if (weaponActivated != null)
        {
            weaponActivated.SetActive(true);
            StartCoroutine(PingPongScale(weaponActivated.transform, 2f));
            StartCoroutine(ScaleDown(weaponActivated.transform, 0.3f));
            StartCoroutine(DeactivateAfter(weaponActivated, 2.3f));
        }

        // Countdown
        yield return StartCoroutine(CountdownFill(activeDuration, baseScale));

        // Disable FX
        if (weaponDisable != null)
        {
            weaponDisable.SetActive(true);
            yield return StartCoroutine(PingPongScale(weaponDisable.transform, 0.8f));
            yield return StartCoroutine(FadeOut(weaponDisable, 0.5f));
            weaponDisable.SetActive(false);
        }

        // Fade out
        t = 0f;
        while (t < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            t += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;

        if (glowImage != null)
            glowImage.transform.localScale = baseScale;
    }

    private IEnumerator CountdownFill(float activeDuration, Vector3 baseScale)
    {
        float timeLeft = activeDuration;
        while (timeLeft > 0f)
        {
            timerBar.fillAmount = timeLeft / activeDuration;

            if (glowImage != null)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.3f;
                glowImage.transform.localScale = baseScale * pulse;
            }

            timeLeft -= Time.deltaTime;
            yield return null;
        }
        timerBar.fillAmount = 0f;
    }

    // Helpers
    private IEnumerator PingPongScale(Transform target, float duration)
    {
        float elapsed = 0f;
        Vector3 baseScale = target.localScale;

        while (elapsed < duration)
        {
            float pingpong = Mathf.PingPong(elapsed * 2f, 1f);
            target.localScale = baseScale * (1f + pingpong * 0.3f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.localScale = baseScale;
    }

    private IEnumerator ScaleDown(Transform target, float duration)
    {
        Vector3 start = target.localScale;
        Vector3 end = Vector3.zero;
        float t = 0f;

        while (t < duration)
        {
            target.localScale = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        target.localScale = end;
    }

    private IEnumerator FadeOut(GameObject obj, float duration)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg == null) cg = obj.AddComponent<CanvasGroup>();

        float t = 0f;
        while (t < duration)
        {
            cg.alpha = Mathf.Lerp(1f, 0f, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        cg.alpha = 0f;
    }



    private IEnumerator DeactivateAfter(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null) obj.SetActive(false);
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
        // Initialize cache with current RAW damage via universal calculator
        int soldierAttack = soldierBank != null ? soldierBank.SoldierAttack : 1;
        lastShownRawDamage = DamageCalculator.CalculateDamageForAttackLevel(gunDatabase, gunType, soldierAttack);
    }

    public void OnAttackInitialized(int level)
    {
    }
}