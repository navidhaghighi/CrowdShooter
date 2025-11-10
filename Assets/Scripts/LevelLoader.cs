using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public EnemyManager enemyManager;
    public WaveController waveController;
    public LevelData currentLevel;
    private bool allWavesDone;
    private bool hasStarted = false;

    public Transform gateParent;
    public Transform enemyParent;
    public Transform environmentRoot;
    public CombatUnitManager unitManager;
    public HeroManager heroManager;

    public GunController gunController;
    public Transform playerTarget;

    public GameObject slideToBeginUI; // Assign in Inspector

    private Vector2 swipeStartPos;
    private bool swipeDetected = false;

    void Start()
    {
        // Show "Slide to Begin" UI
        if (slideToBeginUI != null)
            slideToBeginUI.SetActive(true);
    }

    void Update()
    {
        if (hasStarted) return;

        DetectSwipeGesture();
    }

    private void DetectSwipeGesture()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                swipeStartPos = touch.position;
            }
            else if (touch.phase == TouchPhase.Moved)
            {
                float deltaX = touch.position.x - swipeStartPos.x;
                if (Mathf.Abs(deltaX) > 50f) // Adjust threshold as needed
                {
                    StartGame();
                }
            }
        }

        // Optional: mouse fallback for testing in editor
        if (Input.GetMouseButtonDown(0))
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        hasStarted = true;
        if (slideToBeginUI != null)
            slideToBeginUI.SetActive(false);

        LoadLevel(currentLevel);
    }

    public void LoadLevel(LevelData level)
    {
        unitManager.ClearAll();
        unitManager.InitializeLevel(level);
        heroManager.SpawnHeroes(LoadoutManager.Instance.equippedHeroes);
        waveController.StartWaves(level, OnAllWavesDone);
        gunController.StartShooting();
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
        LevelCompleteUI.Instance.ShowLevelComplete();
        LevelProgressionManager.Instance.MarkLevelComplete(currentLevel);
    }

    public void Continue()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
