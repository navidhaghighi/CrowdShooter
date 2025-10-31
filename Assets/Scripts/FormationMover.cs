using UnityEngine;

public class FormationMover : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float horizontalLimit = 5f;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;
    public float stopDelay = 0.5f;

    public CombatUnitManager unitManager;
    private float zeroDeltaTimer = 0f;

    void Update()
    {
#if UNITY_EDITOR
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
                MoveHorizontally(delta.x);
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
                MoveHorizontally(touch.deltaPosition.x);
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

    void StopMoving()
    {
        if (unitManager != null)
        {
            unitManager.StopStrafing();
        }
    }

    void MoveHorizontally(float deltaX)
    {
        float movement = deltaX * moveSpeed * Time.deltaTime * 0.1f;

        if (unitManager != null)
        {
            foreach (var unit in unitManager.GetAllUnits())
            {
                if (unit == null) continue;

                Vector3 current = unit.transform.position;
                float clampedX = Mathf.Clamp(current.x + movement, -horizontalLimit, horizontalLimit);
                unit.transform.position = new Vector3(clampedX, current.y, current.z);
            }

            unitManager.StrafeUnits(deltaX);
        }
    }
}
