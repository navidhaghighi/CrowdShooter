using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GunBannerController : MonoBehaviour, IGunChangeReaction, IAttackUpgradeReaction
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Image gunIcon;
    [SerializeField] private Image timerBar;
    [SerializeField] private Image glowImage;
    [SerializeField] private float fadeDuration = 0.3f;

    [Header("Extra FX Objects")]
    [SerializeField] private GameObject weaponActivated;   // popup when boost starts
    [SerializeField] private GameObject weaponDisable;     // popup when boost ends

    [Header("Gun Sprites")]
    [SerializeField] private Sprite defaultGunSprite;
    [SerializeField] private List<GunSpriteEntry> gunSpriteEntries;

    [Header("Database")]
    [SerializeField] private GunDatabase gunDatabase;      // assign in Inspector

    private Dictionary<GunController.GunType, GunSpriteEntry> gunSpriteLookup;
    private Coroutine sequence;

    private int lastShownDamage = 0; // track previous gun damage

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

    private void ShowTemporaryGun(string gunName, GunSpriteEntry entry, float duration, int previousDamage, int currentDamage)
    {
        // First line: Gun equipped
        string equippedText = $"{gunName} Equipped";

        // Second line: Damage change
        string damageText = $"Damage: {previousDamage} → {currentDamage}";

        label.text = $"{equippedText}\n{damageText}";

        Sprite finalSprite = entry != null && entry.sprite != null ? entry.sprite : defaultGunSprite;
        gunIcon.sprite = finalSprite;
        timerBar.fillAmount = 1f;

        if (entry != null)
        {
            gunIcon.rectTransform.sizeDelta = new Vector2(entry.width, entry.height);
        }

        // ✅ Reset scale before reuse
        if (weaponActivated != null)
            weaponActivated.transform.localScale = Vector3.one;

        if (weaponDisable != null)
            weaponDisable.transform.localScale = Vector3.one;

        if (sequence != null)
            StopCoroutine(sequence);

        sequence = StartCoroutine(FadeSequence(duration));
    }

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        if (activeDuration <= 0f)
            return;

        GunSpriteEntry entry = gunSpriteLookup.ContainsKey(newGunType) ? gunSpriteLookup[newGunType] : null;


        // ✅ Use DamageCalculator for consistency
        int newDamage = DamageCalculator.CalculateDamage(gunDatabase,newGunType);

        int previousDamage = lastShownDamage;
        lastShownDamage = newDamage;

        ShowTemporaryGun(newGunType.ToString(), entry, activeDuration, previousDamage, newDamage);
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

        // 🔥 Weapon Activated FX
        if (weaponActivated != null)
        {
            weaponActivated.SetActive(true);
            yield return StartCoroutine(PingPongScale(weaponActivated.transform, 2f));
            yield return StartCoroutine(ScaleDown(weaponActivated.transform, 0.3f));
            weaponActivated.SetActive(false);
        }

        // Active timer countdown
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

        // 🔥 Weapon Disable FX
        if (weaponDisable != null)
        {
            weaponDisable.SetActive(true);
            yield return StartCoroutine(PingPongScale(weaponDisable.transform, 0.8f));
            yield return StartCoroutine(FadeOut(weaponDisable, 0.5f));
            weaponDisable.SetActive(false);
        }

        // Fade out banner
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

    // 🔧 Helpers
    private IEnumerator PingPongScale(Transform target, float duration)
    {
        float elapsed = 0f;
        Vector3 baseScale = target.localScale;

        while (elapsed < duration)
        {
            float pingpong = Mathf.PingPong(elapsed * 2f, 1f); // oscillates between 0–1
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
        if (cg == null)
        {
            cg = obj.AddComponent<CanvasGroup>();
        }

        float t = 0f;
        while (t < duration)
        {
            cg.alpha = Mathf.Lerp(1f, 0f, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        cg.alpha = 0f;
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
        lastShownDamage = DamageCalculator.CalculateDamage(gunDatabase, gunType);
    }

    public void OnAttackUpgrade(int oldValue, int newValue, int newLevel)
    {
        lastShownDamage = newValue;
    }
}