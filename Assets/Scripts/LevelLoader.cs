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
        Instantiate(level.environmentPrefab, environmentRoot.position, Quaternion.identity, environmentRoot);

        for (int i = 0; i < level.gatePrefabs.Length; i++)
        {
            GameObject gate = Instantiate(level.gatePrefabs[i], level.gatePositions[i], Quaternion.identity, gateParent);
            var approach = gate.GetComponent<ApproachPlayer>();

            GateTrigger trigger = gate.GetComponent<GateTrigger>();

            if (trigger != null)
            {
                UnityAction<int> action = gateEffectHandler.ApplyGateEffect;
                trigger.onGateTriggered.AddListener(action);
            }

            if (approach != null)
            {
                approach.SetTarget(playerTarget);
            }
        }

        for (int i = 0; i < level.enemyPrefabs.Length; i++)
        {
            GameObject enemy = Instantiate(level.enemyPrefabs[i], level.enemySpawnPoints[i], Quaternion.identity, enemyParent);
            var approach = enemy.GetComponent<ApproachPlayer>();
            if (approach != null)
            {
                approach.SetTarget(playerTarget);
            }
        }

        soldierManager.ClearAll();
        soldierManager.AddUnits(level.startingSoldiers);
        waveController.StartWaves();
        if (level.backgroundMusic)
        {
            AudioSource audio = GetComponent<AudioSource>();
            audio.clip = level.backgroundMusic;
            audio.Play();
        }
    }

}
