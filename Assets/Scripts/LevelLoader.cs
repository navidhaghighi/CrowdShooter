using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public EnemyManager enemyManager; // Assign in Inspector
    public WaveController waveController; // Assign in Inspector
    public LevelData currentLevel;
    private bool allWavesDone;
    public Transform gateParent;
    public Transform enemyParent;
    public Transform environmentRoot;
    public CombatUnitManager unitManager;
    public HeroManager heroManager;

    public GateEffectHandler gateEffectHandler; // Drag from scene

    void Start()
    {
        LoadLevel(currentLevel);
    }

    public Transform playerTarget; // Assign in Inspector or find at runtime

    public void LoadLevel(LevelData level)
    {
        unitManager.ClearAll();

        // ✅ Initialize environment (optional)
        // Instantiate(level.environmentPrefab); // if needed

        // ✅ Pass level data to unitManager
        unitManager.InitializeLevel(level);

        // ✅ Pass hero loadout to heroSpawner
        heroManager.SpawnHeroes(LoadoutManager.Instance.equippedHeroes);
        // ✅ Start waves
        waveController.StartWaves(level.spawnSections,OnAllWavesDone);

        // ✅ Play music
        if (level.backgroundMusic)
        {
            AudioSource audio = GetComponent<AudioSource>();
            audio.clip = level.backgroundMusic;
            audio.Play();
        }
    }

    public void OnAllWavesDone()
    {
        enemyManager.RegisterAllEnemiesDeadFunction(OnAllEnemiesDied);
    }

    public void OnAllEnemiesDied()
    {
        if (allWavesDone) return;
        allWavesDone = true;
        Debug.Log("All waves and enemies cleared!");
        // Trigger level completion logic here
        LevelCompleteUI.Instance.ShowLevelComplete();
        LevelProgressionManager.Instance.MarkLevelComplete(currentLevel);
    }

    public void Continue()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
