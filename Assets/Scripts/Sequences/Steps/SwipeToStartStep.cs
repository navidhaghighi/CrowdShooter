using UnityEngine;

public class SwipeToStartStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private bool isRunning;

    public void Run()
    {
        isRunning = true;
    }

    private void Update()
    {
        if (!isRunning) return;

        // Example: detect horizontal swipe
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Ended && Mathf.Abs(touch.deltaPosition.x) > 50f)
            {
                IsSuccessful = true;
                IsFinished = true;
                isRunning = false;
            }
        }

        // Optional: allow mouse drag for editor testing
        if (Input.GetMouseButtonUp(0))
        {
            IsSuccessful = true;
            IsFinished = true;
            isRunning = false;
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        isRunning = false;
    }
}
