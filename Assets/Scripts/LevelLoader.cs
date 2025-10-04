using UnityEngine;
using UnityEngine.Events;

public class LevelLoader : MonoBehaviour
{
    public WaveController waveController; // Assign in Inspector
    public LevelData currentLevel;

    public Transform gateParent;
    public Transform enemyParent;
    public Transform environmentRoot;
    public SoldierManager soldierManager;

    public GateEffectHandler gateEffectHandler; // Drag from scene

    void Start()
    {
        LoadLevel(currentLevel);
    }

    public Transform playerTarget; // Assign in Inspector or find at runtime

    public void LoadLevel(LevelData level)
    {
        //instantiate environment (optional)
        Instantiate(level.environmentPrefab, environmentRoot.position, Quaternion.identity, environmentRoot);

        soldierManager.ClearAll();
        soldierManager.SpawnSoldiers(level.startingSoldiers);
        waveController.StartWaves();
        if (level.backgroundMusic)
        {
            AudioSource audio = GetComponent<AudioSource>();
            audio.clip = level.backgroundMusic;
            audio.Play();
        }
    }

}
