using UnityEngine;
using System.Collections.Generic;

public class FormationMover : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float horizontalLimit = 5f;
    public float stopDelay = 0.5f;
    public float spawnInputDelay = 0.3f;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;
    private float zeroDeltaTimer = 0f;
    private float spawnTimer = 0f;

    public CombatUnitManager unitManager;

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
        if (unitManager == null) return;

        var units = unitManager.GetAllUnits();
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
        var units = unitManager.GetAllUnits();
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
    }
}
