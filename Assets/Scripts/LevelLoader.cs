using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour,IHerdReaction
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
        // unitManager.ClearAll(); // optional
        // unitManager.InitializeLevel(level); // remove this

        GameObject soldierPrefab = Resources.Load<GameObject>(level.soldierPrefabPath);
        unitManager.SpawnSoldiers(level.startingSoldiers, soldierPrefab, (unit) =>
        {
            var soldier = unit as Soldier;
            var gunData = unitManager.gunDatabase.GetGun(soldier.GetGunType());
            soldier?.Initialize(gunData.type, gunData?.gunPrefab, unitManager.gunDatabase,OnSoldierDied);
            soldier.isStartingSoldier = true;
        });

        waveController.StartWaves(level, OnAllWavesDone);
        gunController.StartShooting();
        if (level.backgroundMusic)
        {
            AudioSource audio = GetComponent<AudioSource>();
            audio.clip = level.backgroundMusic;
            audio.Play();
        }
    }

    public void OnSoldierDied(CombatUnit soldier)
    {
        // Check if all soldiers are dead
       /* if (unitManager.() == 0)
        {
            Debug.Log("All soldiers have died. Level Failed.");
            LevelCompleteUI.Instance.ShowLevelFailed();
        }*/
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

    public void OnHerdCountChanged(int newCount, bool gained)
    {
        if (newCount == 0)//all soldiers died 
        {
            Debug.LogError("YOU FAILED");
        }
    }
}
