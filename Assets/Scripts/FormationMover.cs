using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FormationMover : MonoBehaviour
{
    private bool shouldMove = false;
    public float moveSpeed = 10f;
    public float horizontalLimit = 5f;
    public float stopDelay = 0.5f;
    public float spawnInputDelay = 0.3f;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;
    private float zeroDeltaTimer = 0f;
    private float spawnTimer = 0f;


    private float formationCenterX = 0f;
    private Dictionary<CombatUnit, float> unitOffsetX = new();
    [SerializeField]
    private SoldierHerdController herdController;

#if UNITY_EDITOR
    private int lastScreenWidth;
    private int lastScreenHeight;
    private float resolutionChangeCooldown = 0f;
#endif

    void Start()
    {
#if UNITY_EDITOR
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
#endif
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer < spawnInputDelay) return;

#if UNITY_EDITOR
        // Detect resolution change and suppress input briefly
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            resolutionChangeCooldown = 0.2f;
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
        }

        if (resolutionChangeCooldown > 0f)
        {
            resolutionChangeCooldown -= Time.deltaTime;
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPosition = Input.mousePosition;
            isDragging = true;
            zeroDeltaTimer = 0f;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            StopMoving();
        }
        else if (isDragging)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastTouchPosition;

            if (Mathf.Abs(delta.x) > 0.01f)
            {
                float normalizedDelta = delta.x / Screen.width;
                MoveFormation(normalizedDelta * moveSpeed);
                zeroDeltaTimer = 0f;
            }
            else
            {
                zeroDeltaTimer += Time.deltaTime;
                if (zeroDeltaTimer >= stopDelay)
                {
                    StopMoving();
                }
            }

            lastTouchPosition = Input.mousePosition;
        }
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                float normalizedDelta = touch.deltaPosition.x / Screen.width;
                MoveFormation(normalizedDelta * moveSpeed);
                zeroDeltaTimer = 0f;
            }
            else
            {
                zeroDeltaTimer += Time.deltaTime;
                if (zeroDeltaTimer >= stopDelay)
                {
                    StopMoving();
                }
            }
        }
        else
        {
            zeroDeltaTimer += Time.deltaTime;
            if (zeroDeltaTimer >= stopDelay)
            {
                StopMoving();
            }
        }
#endif
    }

    public void ResetSpawnTimer()
    {
        spawnTimer = 0f;
    }

    public void CacheOffsets()
    {

        var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.GetAllSoldiers();
        var soldiers = units.FindAll(u => u is Soldier);
        if (soldiers.Count == 0) return;

        formationCenterX = 0f;
        unitOffsetX.Clear();

        foreach (var unit in soldiers)
        {
            formationCenterX += unit.transform.position.x;
        }

        formationCenterX /= soldiers.Count;

        foreach (var unit in soldiers)
        {
            float offset = unit.transform.position.x - formationCenterX;
            unitOffsetX[unit] = offset;
        }
    }

    void MoveFormation(float movement)
    {
        var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.GetAllSoldiers();
        if (units.Count == 0) return;

        float leftmostX = float.MaxValue;
        float rightmostX = float.MinValue;

        foreach (var unit in units)
        {
            if (unit == null) continue;
            float x = unit.transform.position.x;
            if (x < leftmostX) leftmostX = x;
            if (x > rightmostX) rightmostX = x;
        }

        if (movement < 0 && leftmostX <= -horizontalLimit) return;
        if (movement > 0 && rightmostX >= horizontalLimit) return;

        herdController.Slide(movement, 1f);
    }

    void StopMoving()
    {
        // Optional: reset herd velocity or leave empty
        shouldMove = false;
    }



    private IEnumerator SlideToCenter()
    {
        float threshold = 0.1f;
        float duration = 1.5f;
        float elapsed = 0f;

        // Get current center X of formation
        var units = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey)?.GetAllSoldiers();
        if (units.Count == 0) yield break;

        float currentCenterX = 0f;
        foreach (var unit in units)
        {
            currentCenterX += unit.transform.position.x;
        }
        currentCenterX /= units.Count;

        while (Mathf.Abs(currentCenterX) > threshold && elapsed < duration)
        {
            float delta = -currentCenterX * 0.1f; // proportional correction
            herdController.Slide(delta, 1f);

            yield return null;
            elapsed += Time.deltaTime;

            // Recalculate center
            currentCenterX = 0f;
            foreach (var unit in units)
            {
                currentCenterX += unit.transform.position.x;
            }
            currentCenterX /= units.Count;
        }
    }

    public void StartMoving()
    {
        shouldMove = true;
    }




}
