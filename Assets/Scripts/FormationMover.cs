using UnityEngine;

public class FormationMover : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float horizontalLimit = 5f;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPosition = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
        else if (isDragging)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastTouchPosition;
            MoveHorizontally(delta.x);
            lastTouchPosition = Input.mousePosition;
        }
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                MoveHorizontally(touch.deltaPosition.x);
            }
        }
#endif
    }

    void MoveHorizontally(float deltaX)
    {
        float movement = deltaX * moveSpeed * Time.deltaTime * 0.1f;
        Vector3 newPosition = transform.position + new Vector3(movement, 0f, 0f);
        newPosition.x = Mathf.Clamp(newPosition.x, -horizontalLimit, horizontalLimit);
        transform.position = newPosition;
    }
}
