using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using static GunController;

public class SoundManager : MonoBehaviour
{
    [Header("Mixer Groups")]
    public AudioMixerGroup bombGroup;
    public AudioMixerGroup soldierGroup;
    public AudioMixerGroup gunGroup;
    public AudioMixerGroup ambientGroup;

    public static SoundManager Instance;

    [Header("Audio Settings")]
    public float defaultVolume = 0.5f;
    public float queueDelay = 0.05f;
    public AudioSource audioSourcePrefab;
    public int poolSize = 5;

    private GunType currentLoopGunType = GunType.Pistol; // default

    [Header("Volume Overrides")]
    [Range(0f, 1f)] public float gunVolume = 0.4f;
    [Range(0f, 1f)] public float gateVolume = 0.8f;
    [Range(0f, 1f)] public float spawnVolume = 1f;
    [Range(0f, 1f)] public float hornVolume = 0.3f;
    [Range(0f, 1f)] public float zombieVolume = 0.3f;

    // ---- Inspector-driven dictionaries ----
    [System.Serializable]
    public class SoundEntry
    {
        public string key;
        public AudioClip clip;
    }

    public enum VolumeGroup
    {
        Default,
        Gun,
        Gate,
        Spawn,
        Horn,
        Zombie
    }

    [System.Serializable]
    public class VolumeEntry
    {
        public string key;
        public VolumeGroup group = VolumeGroup.Default;
    }

    [Header("Sound library (Inspector key → clip)")]
    public List<SoundEntry> soundEntries = new();

    [Header("Volume groups (Inspector key → group)")]
    public List<VolumeEntry> volumeEntries = new();

    // Built runtime dictionaries
    private Dictionary<string, AudioClip> soundLibrary;
    private Dictionary<string, VolumeGroup> volumeGroups;

    // Pools/queues
    public List<AudioSource> gunfirePool = new List<AudioSource>();
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        BuildInspectorLibraries();

        // Build gunfire pool
        gunfirePool = new List<AudioSource>();
        for (int i = 0; i < poolSize; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            gunfirePool.Add(src);
        }
    }

    private void BuildInspectorLibraries()
    {
        soundLibrary = new Dictionary<string, AudioClip>();
        foreach (var entry in soundEntries)
        {
            if (!string.IsNullOrEmpty(entry.key) && entry.clip != null)
                soundLibrary[entry.key] = entry.clip;
        }

        volumeGroups = new Dictionary<string, VolumeGroup>();
        foreach (var v in volumeEntries)
        {
            if (!string.IsNullOrEmpty(v.key))
                volumeGroups[v.key] = v.group;
        }
    }

    // Keep track of active loops by key
    private Dictionary<string, AudioSource> activeLoops = new();

    public void StartLoop(string soundKey, Vector3 position, float volume = -1f)
    {
        // Already looping? Do nothing
        if (activeLoops.ContainsKey(soundKey) && activeLoops[soundKey] != null && activeLoops[soundKey].isPlaying)
            return;

        if (!soundLibrary.TryGetValue(soundKey, out var clip) || clip == null) return;

        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);

        AudioSource source = Instantiate(audioSourcePrefab, position, Quaternion.identity);
        source.outputAudioMixerGroup = gunGroup; // or route by key
        source.loop = true;
        source.clip = clip;
        source.volume = finalVolume;
        source.Play();

        activeLoops[soundKey] = source;
    }

    public void StopLoop(string soundKey)
    {
        if (!activeLoops.TryGetValue(soundKey, out var source) || source == null) return;

        source.Stop();
        Destroy(source.gameObject);
        activeLoops.Remove(soundKey);
    }

    private float GetVolumeFor(string soundKey)
    {
        if (!volumeGroups.TryGetValue(soundKey, out var group))
            return defaultVolume;

        return group switch
        {
            VolumeGroup.Gun => gunVolume,
            VolumeGroup.Gate => gateVolume,
            VolumeGroup.Spawn => spawnVolume,
            VolumeGroup.Zombie => zombieVolume,
            _ => defaultVolume
        };
    }

    public void PlaySound(string soundKey)
    {
        PlaySound(soundKey, Vector3.zero);
    }

    public void PlaySound(string soundKey, Vector3 position, float volume = -1f)
    {
        if (!soundLibrary.TryGetValue(soundKey, out var clip) || clip == null) return;

        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);
        AudioSource source = Instantiate(audioSourcePrefab, position, Quaternion.identity);

        // Route by simple key checks
        if (soundKey.Contains("bomb"))
        {
            source.outputAudioMixerGroup = bombGroup;

            var hpFilter = source.gameObject.AddComponent<AudioHighPassFilter>();
            hpFilter.cutoffFrequency = 30f;
            hpFilter.highpassResonanceQ = 1f;
        }
        else if (soundKey.Contains("soldier"))
        {
            source.outputAudioMixerGroup = soldierGroup;
        }
        else if (soundKey.Contains("gun"))
        {
            source.outputAudioMixerGroup = gunGroup;
        }
        else
        {
            source.outputAudioMixerGroup = ambientGroup;
        }

        source.PlayOneShot(clip, finalVolume);
        Destroy(source.gameObject, clip.length + 0.5f);
    }

    public void PlayGunshotOnce(GunType gun)
    {
        string key = gun.ToString().ToLower() + "_fire"; // e.g. "pistol_fire", "ak47_fire"
        if (!soundLibrary.TryGetValue(key, out var clip) || clip == null) return;

        AudioSource src = GetAvailableGunfireSource();
        if (src == null) return;

        src.outputAudioMixerGroup = gunGroup;
        src.volume = gunVolume;
        src.loop = false;
        src.pitch = Random.Range(0.95f, 1.05f);
        src.PlayOneShot(clip);
    }

    private AudioSource GetAvailableGunfireSource()
    {
        foreach (var src in gunfirePool)
        {
            if (!src.isPlaying) return src;
        }
        return gunfirePool.Count > 0 ? gunfirePool[Random.Range(0, gunfirePool.Count)] : null;
    }

    public void PlayThroughSource(AudioSource source, string soundKey, float volume = -1f, bool interrupt = true, float pitch = 1f)
    {
        if (source == null || !soundLibrary.TryGetValue(soundKey, out var clip) || clip == null) return;

        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);

        source.volume = finalVolume;
        source.pitch = pitch;
        source.clip = clip;

        if (interrupt) source.Stop();
        source.Play();
    }
}