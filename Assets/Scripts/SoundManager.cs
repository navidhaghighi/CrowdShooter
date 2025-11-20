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

    [Header("Sound Clips")]
    public AudioClip soldierSpawnClip;
    public AudioClip gateHitClip;
    public AudioClip pistolShotClip;
    public AudioClip rifleShotClip;
    public AudioClip carHornClip;
    public AudioClip positiveClip;
    public AudioClip enemyDeathClip;
    public AudioClip enemyHitClip;
    public AudioClip bombDropClip;
    public AudioClip soldierDeathClip;
    public AudioClip bombExplosionClip;
    public AudioClip bombBeepClip;
    public AudioClip negativeBeepClip;

    [Header("Audio Settings")]
    public float defaultVolume = 1f;
    public float queueDelay = 0.05f;
    public AudioSource audioSourcePrefab;

    private GunType currentLoopGunType = GunType.Pistol; // default



    [Header("Volume Overrides")]
    [Range(0f, 1f)] public float gunVolume = 0.4f;
    [Range(0f, 1f)] public float gateVolume = 0.8f;
    [Range(0f, 1f)] public float spawnVolume = 1f;
    [Range(0f, 1f)] public float hornVolume = 0.3f;
    [Range(0f, 1f)] public float zombieVolume = 0.3f;

    [Header("Gunfire Clips")]
    public List<AudioClip> pistolClips = new(); // 3 clips
    public List<AudioClip> rifleClips = new();
    public List<AudioClip> shotgunClips = new();
    public List<AudioClip> laserClips = new();

    private Dictionary<GunType, List<AudioClip>> gunClipSets;


    private Dictionary<string, AudioClip> soundLibrary;
    private Dictionary<string, string> volumeGroups;
    private Dictionary<string, Queue<Vector3>> soundQueues = new();
    private Dictionary<string, AudioSource> queueSources = new();
    private HashSet<string> activeQueues = new();


    public List<AudioSource> gunfirePool = new List<AudioSource>();
    public int poolSize = 5;


    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        BuildLibrary();
        gunClipSets = new Dictionary<GunType, List<AudioClip>>
{
    { GunType.Pistol, pistolClips },
    { GunType.AK47, rifleClips },
    { GunType.Shotgun, shotgunClips },
    { GunType.Laser, laserClips }
};
        gunfirePool = new List<AudioSource>();
        for (int i = 0; i < poolSize; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            gunfirePool.Add(src);
        }

    }

    void BuildLibrary()
    {
        soundLibrary = new Dictionary<string, AudioClip>
        {
            { "unit_spawn", soldierSpawnClip },
            { "gate_hit", gateHitClip },
            { "pistol_fire", pistolShotClip },
            { "rifle_fire", rifleShotClip },
            { "positive", positiveClip },
            { "enemy_death", enemyDeathClip },
            { "enemy_hit", enemyHitClip },
            { "car_horn", carHornClip },
            { "bomb_beep", bombBeepClip },
            { "bomb_explosion", bombExplosionClip },
            { "bomb_drop", bombDropClip},
            { "soldier_death", soldierDeathClip},
            { "negative_beep", negativeBeepClip},
        };

        volumeGroups = new Dictionary<string, string>
        {
            { "unit_spawn", "spawn" },
            { "gate_hit", "gate" },
            { "pistol_fire", "gun" },
            { "rifle_fire", "gun" },
            { "zombie_death", "zombie" },
            { "car_horn", "horn" }
        };
    }

    private float GetVolumeFor(string soundKey)
    {
        if (!volumeGroups.ContainsKey(soundKey)) return defaultVolume;

        string group = volumeGroups[soundKey];
        return group switch
        {
            "gun" => gunVolume,
            "gate" => gateVolume,
            "spawn" => spawnVolume,
            "horn" => hornVolume,
            "zombie" => zombieVolume,
            _ => defaultVolume
        };
    }

    public void PlaySound(string soundKey, Vector3 position, float volume = -1f)
    {
        if (!soundLibrary.ContainsKey(soundKey)) return;

        AudioClip clip = soundLibrary[soundKey];
        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);

        AudioSource source = Instantiate(audioSourcePrefab, position, Quaternion.identity);

        // Route based on sound type
        if (soundKey.Contains("bomb"))
        {
            source.outputAudioMixerGroup = bombGroup;

            // ✅ Add a high-pass filter to carve sub-bass rumble
            var hpFilter = source.gameObject.AddComponent<AudioHighPassFilter>();
            hpFilter.cutoffFrequency = 30f;          // roll off below 50 Hz
            hpFilter.highpassResonanceQ = 1f;        // clean slope, no resonance boost
        }
        else if (soundKey.Contains("soldier"))
            source.outputAudioMixerGroup = soldierGroup;
        else if (soundKey.Contains("gun"))
            source.outputAudioMixerGroup = gunGroup;
        else
            source.outputAudioMixerGroup = ambientGroup;

        source.PlayOneShot(clip, finalVolume);
        Destroy(source.gameObject, clip.length + 0.5f);
    }



    public void QueueSFX(string soundKey, Vector3 position, float volume = -1f)
    {
        if (!soundLibrary.ContainsKey(soundKey)) return;

        if (!soundQueues.ContainsKey(soundKey))
            soundQueues[soundKey] = new Queue<Vector3>();

        soundQueues[soundKey].Enqueue(position);

        if (!activeQueues.Contains(soundKey))
            StartCoroutine(PlayQueuedSFX(soundKey, volume));
    }

    private IEnumerator PlayQueuedSFX(string soundKey, float volume)
    {
        activeQueues.Add(soundKey);

        if (!queueSources.ContainsKey(soundKey))
        {
            GameObject sourceObj = new GameObject($"QueueSource_{soundKey}");
            AudioSource source = sourceObj.AddComponent<AudioSource>();
            source.clip = soundLibrary[soundKey];
            source.volume = volume >= 0f ? volume : GetVolumeFor(soundKey);
            source.playOnAwake = false;
            source.loop = false;
            queueSources[soundKey] = source;
        }

        AudioSource queueSource = queueSources[soundKey];

        while (soundQueues[soundKey].Count > 0)
        {
            Vector3 pos = soundQueues[soundKey].Dequeue();
            queueSource.transform.position = pos;
            queueSource.Stop();
            queueSource.Play();
            yield return new WaitForSeconds(queueDelay);
        }

        activeQueues.Remove(soundKey);
    }



    private List<AudioSource> activeGunLoops = new();
    private Coroutine loopAdjustRoutine;

    public void StartPersistentGunfire(GunType gun, int unitsFiring)
    {
        if (gun != currentLoopGunType)
        {
            StopAllGunfire(); // 🔁 Stop old gun loops
            currentLoopGunType = gun;
        }

        if (loopAdjustRoutine != null)
            StopCoroutine(loopAdjustRoutine);

        loopAdjustRoutine = StartCoroutine(AdjustGunfireLoop(gun, unitsFiring));
    }



    IEnumerator AdjustGunfireLoop(GunType gun, int unitsFiring)
    {
        List<AudioClip> clips = gunClipSets[gun];
        int desiredLoopCount = Mathf.Clamp(unitsFiring, 1, clips.Count);

        // Stop excess loops
        while (activeGunLoops.Count > desiredLoopCount)
        {
            var src = activeGunLoops[activeGunLoops.Count - 1];
            src.Stop();
            activeGunLoops.RemoveAt(activeGunLoops.Count - 1);
        }

        // Start new loops if needed
        while (activeGunLoops.Count < desiredLoopCount)
        {
            AudioSource src = GetAvailableGunfireSource();
            if (src == null) break;

            AudioClip clip = clips[activeGunLoops.Count % clips.Count];
            src.clip = clip;
            src.volume = gunVolume;
            src.loop = true;
            src.Play();

            activeGunLoops.Add(src);
        }

        yield return null;
    }

    public void StopAllGunfire()
    {
        foreach (var src in activeGunLoops)
            src.Stop();

        activeGunLoops.Clear();
        currentLoopGunType = GunType.Pistol; // or GunType.None if you define one
    }


    AudioSource GetAvailableGunfireSource()
    {
        if (gunfirePool == null || gunfirePool.Count == 0)
        {
            Debug.LogWarning("Gunfire pool is empty or not initialized.");
            return null;
        }

        foreach (var src in gunfirePool)
        {
            if (!src.isPlaying) return src;
        }

        // Fallback: return a random one only if pool is non-empty
        return gunfirePool[Random.Range(0, gunfirePool.Count)];
    }






    public void PlayThroughSource(AudioSource source, string soundKey, float volume = -1f, bool interrupt = true, float pitch = 1f)
    {
        if (source == null || !soundLibrary.ContainsKey(soundKey)) return;

        AudioClip clip = soundLibrary[soundKey];
        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);

        source.volume = finalVolume;
        source.pitch = pitch;
        source.clip = clip;

        if (interrupt)
            source.Stop();

        source.Play();
    }

}
