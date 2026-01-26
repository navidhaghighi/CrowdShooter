using UnityEngine;
using System.Collections.Generic;

public class StatusEffectIconReaction : MonoBehaviour, IStatusEffectReaction
{
    [System.Serializable]
    public class EffectIcon
    {
        public GunEffectType effectType;
        public GameObject prefab;
    }

    [SerializeField] private List<EffectIcon> effectIcons;

    // Cache original scales and instances
    private Dictionary<GunEffectType, Transform> iconInstances = new();
    private Dictionary<GunEffectType, Vector3> originalScales = new();

    void Awake()
    {
        // Spawn all icons once, keep hidden (scale = zero)
        foreach (var entry in effectIcons)
        {
            if (entry.prefab == null) continue;

            var instance = Instantiate(entry.prefab, transform);
            instance.transform.localPosition = new Vector3(0, 2f, 0); // above head

            // Cache original scale
            originalScales[entry.effectType] = instance.transform.localScale;

            // Hide initially
            instance.transform.localScale = Vector3.zero;

            iconInstances[entry.effectType] = instance.transform;
        }
    }

    private void OnDisable()
    {
        // Reset all icons to zero scale when disabled
        foreach (var icon in iconInstances.Values)
        {
            icon.localScale = Vector3.zero;
        }
    }

    public void OnEffectApplied(GunEffectType effect, GameObject enemy)
    {
        StopAllCoroutines();
        if (iconInstances.TryGetValue(effect, out var icon))
        {
            // Start ping-pong scaling coroutine
            if(gameObject.activeInHierarchy)
                StartCoroutine(ScaleIcon(icon, originalScales[effect], true));
        }
    }

    public void OnEffectRemoved(GunEffectType effect, GameObject enemy)
    {
        StopAllCoroutines();
        if (iconInstances.TryGetValue(effect, out var icon))
        {
            // Shrink back to zero
            if(gameObject.activeInHierarchy)
                StartCoroutine(ScaleIcon(icon, Vector3.zero, false));
        }
    }

    private System.Collections.IEnumerator ScaleIcon(Transform icon, Vector3 targetScale, bool pingPong)
    {
        float duration = 0.25f;
        Vector3 startScale = icon.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            icon.localScale = Vector3.Lerp(startScale, targetScale, elapsed / duration);
            yield return null;
        }

        icon.localScale = targetScale;

        // If active effect → keep ping-ponging for visibility
        if (pingPong)
        {
            while (true)
            {
                float t = Mathf.PingPong(Time.time * 2f, 1f); // speed factor
                icon.localScale = Vector3.Lerp(originalScales[GetEffectType(icon)], originalScales[GetEffectType(icon)] * 1.2f, t);
                yield return null;
            }
        }
    }

    // Helper to reverse lookup effect type by transform
    private GunEffectType GetEffectType(Transform icon)
    {
        foreach (var kvp in iconInstances)
        {
            if (kvp.Value == icon)
                return kvp.Key;
        }
        return GunEffectType.Stun; // fallback
    }
}