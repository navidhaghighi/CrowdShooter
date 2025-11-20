using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class GateSpikeReaction : MonoBehaviour, IGateValueReaction
{
    [Header("Spike Settings")]
    [SerializeField] private Transform spikesParent; // Parent containing spike instances; leave null to use this transform
    [SerializeField] private bool includeChildren = true; // Only used if spikesParent is null

    [Header("Preview (Editor)")]
    [SerializeField] private bool previewInEditMode = true;
    [SerializeField] private int previewValue = 0;

    [Header("Debug")]
    [SerializeField] private bool verboseLogs = true;
    [SerializeField] private bool logOnEveryApply = true; // logs each OnGateValueChanged/ApplyValue
    [SerializeField] private int logFirstNOrder = 10;     // how many of the shuffled order to print
    [SerializeField] private bool logNamesInOrder = false;

    private List<GameObject> spikes = new List<GameObject>();
    private List<GameObject> shuffledSpikes = new List<GameObject>();
    private bool hasReceivedValue = false;
    private int maxGateValue = 1; // set by first OnGateValueChanged
    private bool initialized = false;

    private void Initialize()
    {
        if (verboseLogs) Debug.Log($"[GateSpikeReactionPermanent] OnEnable on {name}");
        CacheSpikes();
        ShuffleSpikes();
        initialized = true;
        ApplyValue(previewValue);
    }

    private void CacheSpikes()
    {
        spikes.Clear();

        Transform parent = spikesParent != null ? spikesParent : transform;

        if (includeChildren || spikesParent != null)
        {
            foreach (Transform child in parent)
            {
                if (child == null) continue;
                spikes.Add(child.gameObject);
            }
        }
        else
        {
            // Only this transform, if it has a spike component directly (rare)
            if (parent != null) spikes.Add(parent.gameObject);
        }

        if (verboseLogs) Debug.Log($"[GateSpikeReactionPermanent] Cached {spikes.Count} spikes under {(spikesParent != null ? spikesParent.name : name)}");
    }

    private void ShuffleSpikes()
    {
        shuffledSpikes = new List<GameObject>(spikes);

        // Fisher–Yates shuffle
        for (int i = 0; i < shuffledSpikes.Count; i++)
        {
            int rand = Random.Range(i, shuffledSpikes.Count);
            var temp = shuffledSpikes[i];
            shuffledSpikes[i] = shuffledSpikes[rand];
            shuffledSpikes[rand] = temp;
        }

        if (verboseLogs)
        {
            Debug.Log($"[GateSpikeReactionPermanent] Shuffled order ready: {shuffledSpikes.Count} entries");
            if (logNamesInOrder)
            {
                int limit = Mathf.Min(logFirstNOrder, shuffledSpikes.Count);
                for (int i = 0; i < limit; i++)
                {
                    var n = shuffledSpikes[i] ? shuffledSpikes[i].name : "NULL";
                    Debug.Log($"[GateSpikeReactionPermanent] Order[{i}]: {n}");
                }
            }
        }
    }

    public void OnGateValueChanged(int value)
    {
        if (!initialized)
        {
            if (verboseLogs) Debug.LogWarning("[GateSpikeReactionPermanent] Received value before initialization; initializing now.");
            Initialize();
        }

        if (!hasReceivedValue)
        {
            maxGateValue = Mathf.Max(1, value); // first call sets max
            hasReceivedValue = true;
            if (verboseLogs) Debug.Log($"[GateSpikeReactionPermanent] First value received: {value}. maxGateValue set to {maxGateValue}");
        }

        ApplyValue(value);
    }

    private void ApplyValue(int value)
    {
        if (shuffledSpikes == null || shuffledSpikes.Count == 0)
        {
            if (verboseLogs) Debug.LogWarning("[GateSpikeReactionPermanent] No spikes cached; nothing to apply.");
            return;
        }

        int clampedValue = Mathf.Clamp(value, 0, maxGateValue);

        // Integer ratio: how many spikes should remain active (but we never reactivate once off)
        int targetActiveCount = Mathf.RoundToInt((clampedValue * shuffledSpikes.Count) / (float)maxGateValue);

        if (logOnEveryApply)
            Debug.Log($"[GateSpikeReactionPermanent] ApplyValue on {name}: value={value}, clamped={clampedValue}, max={maxGateValue}, targetActive={targetActiveCount}/{shuffledSpikes.Count}");

        // Deactivate spikes beyond target count, but never turn any inactive spike back on
        int deactivatedThisFrame = 0;
        for (int i = targetActiveCount; i < shuffledSpikes.Count; i++)
        {
            var go = shuffledSpikes[i];
            if (go == null) continue;

            if (go.activeSelf)
            {
                go.SetActive(false);
                deactivatedThisFrame++;
                if (verboseLogs) Debug.Log($"[GateSpikeReactionPermanent] Deactivated spike index={i} name={go.name}");
            }
        }

        // IMPORTANT: No reactivation path — once off, remains off.
        // If you ever want reactivation when value increases, add logic below to turn on for i < targetActiveCount.

        if (logOnEveryApply)
            Debug.Log($"[GateSpikeReactionPermanent] Frame summary: deactivated={deactivatedThisFrame}, activeRemaining≈{CountActive()}");
    }

    private int CountActive()
    {
        int c = 0;
        for (int i = 0; i < shuffledSpikes.Count; i++)
        {
            var go = shuffledSpikes[i];
            if (go != null && go.activeSelf) c++;
        }
        return c;
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying && previewInEditMode)
        {
            ApplyValue(previewValue);
        }
    }
#endif

    [ContextMenu("Reset Spikes (Reactivate All)")]
    public void ResetSpikes()
    {
        int reactivated = 0;
        foreach (var go in shuffledSpikes)
        {
            if (go == null) continue;
            if (!go.activeSelf)
            {
                go.SetActive(true);
                reactivated++;
            }
        }
        hasReceivedValue = false; // allow first incoming value to set a new max
        if (verboseLogs) Debug.Log($"[GateSpikeReactionPermanent] Reset complete: reactivated={reactivated}. Awaiting new maxGateValue on next OnGateValueChanged.");
    }

    [ContextMenu("Reshuffle Order")]
    public void ReshuffleOrder()
    {
        ShuffleSpikes();
        if (verboseLogs) Debug.Log("[GateSpikeReactionPermanent] Reshuffled order.");
    }
}
