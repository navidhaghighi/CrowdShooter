using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Sound Clips")]
    public AudioClip soldierSpawnClip;
    public AudioClip gateHitClip;
    public AudioClip pistolShotClip;
    public AudioClip rifleShotClip;

    [Header("Audio Settings")]
    public float defaultVolume = 1f;
    public float queueDelay = 0.05f;
    public AudioSource audioSourcePrefab;

    [Header("Volume Overrides")]
    [Range(0f, 1f)] public float gunVolume = 0.6f;
    [Range(0f, 1f)] public float gateVolume = 0.8f;
    [Range(0f, 1f)] public float spawnVolume = 1f;

    private Dictionary<string, AudioClip> soundLibrary;
    private Dictionary<string, string> volumeGroups;
    private Dictionary<string, Queue<Vector3>> soundQueues = new();
    private Dictionary<string, AudioSource> queueSources = new();
    private HashSet<string> activeQueues = new();

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        BuildLibrary();
    }

    void BuildLibrary()
    {
        soundLibrary = new Dictionary<string, AudioClip>
        {
            { "soldier_spawn", soldierSpawnClip },
            { "gate_hit", gateHitClip },
            { "pistol_fire", pistolShotClip },
            { "rifle_fire", rifleShotClip }
        };

        volumeGroups = new Dictionary<string, string>
        {
            { "soldier_spawn", "spawn" },
            { "gate_hit", "gate" },
            { "pistol_fire", "gun" },
            { "rifle_fire", "gun" }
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
            _ => defaultVolume
        };
    }

    public void PlaySound(string soundKey, Vector3 position, float volume = -1f)
    {
        if (!soundLibrary.ContainsKey(soundKey)) return;

        AudioClip clip = soundLibrary[soundKey];
        float finalVolume = volume >= 0f ? volume : GetVolumeFor(soundKey);

        AudioSource source = Instantiate(audioSourcePrefab, position, Quaternion.identity);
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
